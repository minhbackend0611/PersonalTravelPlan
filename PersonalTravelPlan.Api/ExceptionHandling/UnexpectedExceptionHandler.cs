using System.Diagnostics;
using PersonalTravelPlan.Business.Errors;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class UnexpectedExceptionHandler : ExceptionHandler<Exception> {
    private readonly ILogger<UnexpectedExceptionHandler> m_logger;

    public UnexpectedExceptionHandler(ILogger<UnexpectedExceptionHandler> logger) {
        m_logger = logger;
    }

    protected override async ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken) {
        string traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
        m_logger.LogError(exception, "Unhandled request exception. Trace ID: {TraceId}", traceId);

        var result = Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: ErrorMessages.INTERNAL_SERVER_ERROR,
            detail: ErrorMessages.UNEXPECTED_ERROR,
            extensions: new Dictionary<string, object?> {
                ["traceId"] = traceId
            });

        await result.ExecuteAsync(httpContext);
        return true;
    }
}
