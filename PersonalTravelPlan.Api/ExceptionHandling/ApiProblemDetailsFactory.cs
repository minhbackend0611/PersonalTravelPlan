using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Api.Localization;

namespace PersonalTravelPlan.Api.ExceptionHandling;

internal sealed class ApiProblemDetailsFactory {
    private const string PROBLEM_JSON = "application/problem+json";

    private readonly IStringLocalizer<ApiMessages> m_messages;
    private readonly IProblemDetailsService m_problemDetailsService;

    public ApiProblemDetailsFactory(
        IStringLocalizer<ApiMessages> messages,
        IProblemDetailsService problemDetailsService) {
        m_messages = messages;
        m_problemDetailsService = problemDetailsService;
    }

    internal ProblemDetails Create(HttpContext httpContext, ApiProblem descriptor) {
        ProblemDetails problem;
        string? titleKey = descriptor.TitleKey;
        if (descriptor.FieldErrorKeys is { } fieldErrorKeys) {
            var errors = fieldErrorKeys.ToDictionary(
                field => field.Key,
                field => new[] { m_messages[field.Value].Value });
            problem = new HttpValidationProblemDetails(errors);
            titleKey ??= "ValidationFailed";
        } else {
            problem = new ProblemDetails();
            titleKey ??= ApiErrorResponses.GetStatusTitleKey(descriptor.StatusCode);
        }

        problem.Type = descriptor.Type;
        problem.Status = descriptor.StatusCode;
        problem.Title = titleKey is null
            ? ReasonPhrases.GetReasonPhrase(descriptor.StatusCode)
            : m_messages[titleKey].Value;
        problem.Detail = descriptor.DetailKey is null ? null : m_messages[descriptor.DetailKey].Value;
        problem.Extensions["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        return problem;
    }

    internal async ValueTask WriteAsync(
        HttpContext httpContext,
        Exception exception,
        ProblemDetails problem,
        CancellationToken cancellationToken) {
        httpContext.Response.StatusCode = problem.Status
            ?? throw new InvalidOperationException("A status code is required to write problem details.");
        ApiErrorResponses.ApplyLanguageHeaders(httpContext);

        bool written = await m_problemDetailsService.TryWriteAsync(new ProblemDetailsContext {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problem
        });

        if (!written) {
            await httpContext.Response.WriteAsJsonAsync(
                problem,
                problem.GetType(),
                options: null,
                contentType: PROBLEM_JSON,
                cancellationToken: cancellationToken);
        }
    }
}
