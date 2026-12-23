using Microsoft.AspNetCore.Diagnostics;

namespace PersonalTravelPlan.Api.ExceptionHandling;

internal sealed class KnownExceptionHandler : IExceptionHandler {
    private readonly ApiProblemDetailsFactory m_factory;

    public KnownExceptionHandler(ApiProblemDetailsFactory factory) {
        m_factory = factory;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken) {
        var descriptor = ExceptionProblemMappings.Find(exception);
        if (descriptor is null) {
            return false;
        }

        var problem = m_factory.Create(httpContext, descriptor);
        await m_factory.WriteAsync(httpContext, exception, problem, cancellationToken);
        return true;
    }
}
