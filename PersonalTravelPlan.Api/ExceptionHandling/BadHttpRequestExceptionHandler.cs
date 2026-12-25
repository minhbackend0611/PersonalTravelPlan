using PersonalTravelPlan.Business.Exceptions;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class BadHttpRequestExceptionHandler : ExceptionHandler<BadHttpRequestException> {
    protected override async ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        BadHttpRequestException exception,
        CancellationToken cancellationToken) {
        if (exception.StatusCode is < StatusCodes.Status400BadRequest or >= StatusCodes.Status500InternalServerError) {
            return false;
        }

        string type = exception.StatusCode == StatusCodes.Status415UnsupportedMediaType
            ? ProblemTypes.UNSUPPORTED_MEDIA_TYPE
            : ProblemTypes.REQUEST_REJECTED;
        var result = Results.Problem(statusCode: exception.StatusCode, type: type);
        await result.ExecuteAsync(httpContext);
        return true;
    }
}
