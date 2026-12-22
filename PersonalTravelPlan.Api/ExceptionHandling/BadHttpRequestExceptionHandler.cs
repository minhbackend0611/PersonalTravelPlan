namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class BadHttpRequestExceptionHandler : ExceptionHandler<BadHttpRequestException> {
    protected override async ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        BadHttpRequestException exception,
        CancellationToken cancellationToken) {
        if (exception.StatusCode is < StatusCodes.Status400BadRequest or >= StatusCodes.Status500InternalServerError) {
            return false;
        }

        var result = Results.Problem(statusCode: exception.StatusCode);
        await result.ExecuteAsync(httpContext);
        return true;
    }
}
