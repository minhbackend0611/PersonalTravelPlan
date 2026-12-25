using PersonalTravelPlan.Business.Exceptions;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class BusinessExceptionHandler : ExceptionHandler<BusinessException> {
    protected override async ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        BusinessException exception,
        CancellationToken cancellationToken) {
        var result = CreateBusinessError(exception);
        await result.ExecuteAsync(httpContext);
        return true;
    }

    private static IResult CreateBusinessError(BusinessException exception) {
        int statusCode = (int)exception.StatusCode;

        if (exception.Errors.Count == 0) {
            return Results.Problem(statusCode: statusCode, title: exception.Title, detail: exception.Detail);
        }

        var errors = exception.Errors.ToDictionary(
            error => error.Key,
            error => new[] { error.Value });
        return Results.ValidationProblem(errors, statusCode: statusCode, title: exception.Title, detail: exception.Detail);
    }
}
