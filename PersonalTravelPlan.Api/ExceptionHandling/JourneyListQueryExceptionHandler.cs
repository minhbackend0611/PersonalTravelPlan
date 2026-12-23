using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Business.Exceptions;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class JourneyListQueryExceptionHandler : ExceptionHandler<JourneyListQueryException> {
    private readonly IStringLocalizer<ApiMessages> m_messages;

    public JourneyListQueryExceptionHandler(IStringLocalizer<ApiMessages> messages) {
        m_messages = messages;
    }

    protected override async ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        JourneyListQueryException exception,
        CancellationToken cancellationToken) {
        var errors = exception.Errors.ToDictionary(
            error => error.Key,
            error => new[] { m_messages[error.Value].Value });
        var result = Results.ValidationProblem(
            errors,
            statusCode: StatusCodes.Status400BadRequest,
            title: m_messages[nameof(ApiMessages.ValidationFailed)]);

        await result.ExecuteAsync(httpContext);
        return true;
    }
}
