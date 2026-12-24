using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler : IExceptionHandler {
    private readonly ILogger<GlobalExceptionHandler> m_logger;
    private readonly IStringLocalizer<ApiMessages> m_messages;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IStringLocalizer<ApiMessages> messages) {
        m_logger = logger;
        m_messages = messages;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken) {
        IResult result;
        if (exception is BusinessException businessException) {
            result = CreateBusinessError(businessException);
        } else if (exception is BadHttpRequestException badRequest
            && badRequest.StatusCode is >= StatusCodes.Status400BadRequest and < StatusCodes.Status500InternalServerError) {
            result = Results.Problem(statusCode: badRequest.StatusCode);
        } else {
            result = CreateUnexpectedError(httpContext, exception);
        }

        await result.ExecuteAsync(httpContext);
        return true;
    }

    private IResult CreateBusinessError(BusinessException exception) {
        int statusCode = (int)exception.StatusCode;
        string title = m_messages[exception.TitleKey];
        string? detail = exception.DetailKey is { } detailKey ? m_messages[detailKey].Value : null;

        if (exception.Errors.Count == 0) {
            return Results.Problem(statusCode: statusCode, title: title, detail: detail);
        }

        var errors = exception.Errors.ToDictionary(
            error => error.Key,
            error => new[] { ApiErrorResponses.LocalizeValidationMessage(m_messages, error.Value) });
        return Results.ValidationProblem(errors, statusCode: statusCode, title: title, detail: detail);
    }

    private IResult CreateUnexpectedError(HttpContext httpContext, Exception exception) {
        string traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
        m_logger.LogError(exception, "Unhandled request exception. Trace ID: {TraceId}", traceId);

        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: m_messages[nameof(ApiMessages.InternalServerError)],
            detail: m_messages[nameof(ApiMessages.UnexpectedError)],
            extensions: new Dictionary<string, object?> {
                ["traceId"] = traceId
            });
    }
}
