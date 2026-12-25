using System.Diagnostics;
using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class UnexpectedExceptionHandler : ExceptionHandler<Exception> {
    private readonly ILogger<UnexpectedExceptionHandler> m_logger;
    private readonly IStringLocalizer<ApiMessages> m_messages;

    public UnexpectedExceptionHandler(
        ILogger<UnexpectedExceptionHandler> logger,
        IStringLocalizer<ApiMessages> messages) {
        m_logger = logger;
        m_messages = messages;
    }

    protected override async ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken) {
        string traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
        m_logger.LogError(exception, "Unhandled request exception. Trace ID: {TraceId}", traceId);

        var result = Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            type: ProblemTypes.INTERNAL_SERVER_ERROR,
            title: m_messages[nameof(ApiMessages.InternalServerError)],
            detail: m_messages[nameof(ApiMessages.UnexpectedError)],
            extensions: new Dictionary<string, object?> {
                ["traceId"] = traceId
            });

        await result.ExecuteAsync(httpContext);
        return true;
    }
}
