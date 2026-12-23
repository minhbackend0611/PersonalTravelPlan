using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Xunit;

namespace PersonalTravelPlan.Api.Tests;

public sealed class ExceptionHandlingTests {
    [Fact]
    public async Task FallbackReturnsSafeProblemAndLogsTheSameTraceIdOnceAsync() {
        const string INTERNAL_MESSAGE = "This diagnostic must only be available in the log.";
        var exception = new InvalidOperationException(INTERNAL_MESSAGE);
        using var logger = new RecordingErrorLoggerProvider();
        using var factory = new WebApplicationFactory<Program>();
        using var failingApi = CreateFailingApi(factory, exception, logger);
        using var client = failingApi.CreateClient();
        client.DefaultRequestHeaders.Accept.ParseAdd("text/html");

        using var response = await client.GetAsync("/api/journeys/count");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        string body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        var problem = json.RootElement;
        Assert.Equal("about:blank", problem.GetProperty("type").GetString());
        Assert.Equal((int)HttpStatusCode.InternalServerError, problem.GetProperty("status").GetInt32());
        Assert.DoesNotContain(INTERNAL_MESSAGE, body);
        Assert.False(problem.TryGetProperty("errors", out _));

        string traceId = problem.GetProperty("traceId").GetString()!;
        Assert.NotEmpty(traceId);
        var logged = Assert.Single(logger.Errors);
        Assert.Same(exception, logged.Exception);
        Assert.Contains(traceId, logged.Message);
    }

    [Fact]
    public async Task FrameworkBadRequestPreservesItsClientStatusAsync() {
        var exception = new BadHttpRequestException(
            "Internal request diagnostic.",
            StatusCodes.Status413PayloadTooLarge);
        using var logger = new RecordingErrorLoggerProvider();
        using var factory = new WebApplicationFactory<Program>();
        using var badRequestApi = CreateFailingApi(factory, exception, logger);
        using var client = badRequestApi.CreateClient();

        using var response = await client.GetAsync("/api/journeys/count");

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("about:blank", json.RootElement.GetProperty("type").GetString());
        Assert.Equal((int)HttpStatusCode.RequestEntityTooLarge, json.RootElement.GetProperty("status").GetInt32());
        Assert.Empty(logger.Errors);
    }

    private static WebApplicationFactory<Program> CreateFailingApi(
        WebApplicationFactory<Program> factory,
        Exception exception,
        ILoggerProvider logger) {
        return factory.WithWebHostBuilder(builder => {
            builder.UseEnvironment("Testing");
            builder.UseSetting(
                "ConnectionStrings:PersonalTravelPlan",
                "Server=localhost,1;Initial Catalog=NotUsedByExceptionTests;Integrated Security=True;Connect Timeout=1");
            builder.ConfigureLogging(logging => logging.AddProvider(logger));
            builder.ConfigureTestServices(services => {
                services.Configure<MvcOptions>(options => options.Filters.Add(new ThrowingActionFilter(exception)));
            });
        });
    }

    private sealed class ThrowingActionFilter : IActionFilter {
        private readonly Exception m_exception;

        public ThrowingActionFilter(Exception exception) {
            m_exception = exception;
        }

        public void OnActionExecuting(ActionExecutingContext context) {
            throw m_exception;
        }

        public void OnActionExecuted(ActionExecutedContext context) {
        }
    }
}
