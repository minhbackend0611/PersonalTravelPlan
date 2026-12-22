using PersonalTravelPlan.Business.Exceptions;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class JourneyVersionMismatchExceptionHandler : ExceptionHandler<JourneyVersionMismatchException> {
    protected override async ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        JourneyVersionMismatchException exception,
        CancellationToken cancellationToken) {
        var result = Results.Problem(statusCode: StatusCodes.Status412PreconditionFailed);
        await result.ExecuteAsync(httpContext);
        return true;
    }
}
