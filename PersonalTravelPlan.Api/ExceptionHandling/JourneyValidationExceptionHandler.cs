using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class JourneyValidationExceptionHandler : ExceptionHandler<JourneyValidationException> {
    private readonly IStringLocalizer<ApiMessages> m_messages;

    public JourneyValidationExceptionHandler(IStringLocalizer<ApiMessages> messages) {
        m_messages = messages;
    }

    protected override async ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        JourneyValidationException exception,
        CancellationToken cancellationToken) {
        var errors = exception.Errors.ToDictionary(
            error => error.Key,
            error => new[] { ApiErrorResponses.LocalizeValidationMessage(m_messages, error.Value) });
        var result = Results.ValidationProblem(
            errors,
            statusCode: StatusCodes.Status422UnprocessableEntity,
            title: m_messages[nameof(ApiMessages.ValidationFailed)]);

        await result.ExecuteAsync(httpContext);
        return true;
    }
}
