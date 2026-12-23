using Microsoft.AspNetCore.Diagnostics;

namespace PersonalTravelPlan.Api.ExceptionHandling;

internal sealed class UnexpectedExceptionHandler : IExceptionHandler {
    private static readonly ApiProblem s_unexpectedProblem = new(
        StatusCodes.Status500InternalServerError,
        TitleKey: "InternalServerError",
        DetailKey: "UnexpectedError");

    private readonly ILogger<UnexpectedExceptionHandler> m_logger;
    private readonly ApiProblemDetailsFactory m_factory;

    public UnexpectedExceptionHandler(
        ILogger<UnexpectedExceptionHandler> logger,
        ApiProblemDetailsFactory factory) {
        m_logger = logger;
        m_factory = factory;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken) {
        var problem = m_factory.Create(httpContext, s_unexpectedProblem);
        m_logger.LogError(
            exception,
            "Unhandled request exception. Trace ID: {TraceId}",
            problem.Extensions["traceId"]);

        await m_factory.WriteAsync(httpContext, exception, problem, cancellationToken);
        return true;
    }
}
