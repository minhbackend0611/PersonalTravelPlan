using Microsoft.AspNetCore.Diagnostics;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public abstract class ExceptionHandler<TException> : IExceptionHandler where TException : Exception {
    public ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken) {
        if (exception is not TException typedException) {
            return ValueTask.FromResult(false);
        }

        return HandleAsync(httpContext, typedException, cancellationToken);
    }

    protected abstract ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        TException exception,
        CancellationToken cancellationToken);
}
