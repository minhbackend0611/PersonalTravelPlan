using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;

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
            error => new[] {
                error.Key == nameof(JourneyListRequest.PageSize)
                    ? m_messages[
                        error.Value,
                        JourneyListRequest.MIN_PAGE_SIZE,
                        JourneyListRequest.MAX_PAGE_SIZE].Value
                    : ApiErrorResponses.LocalizeValidationMessage(m_messages, error.Value)
            });
        var result = Results.ValidationProblem(
            errors,
            statusCode: StatusCodes.Status400BadRequest,
            title: m_messages[nameof(ApiMessages.ValidationFailed)]);

        await result.ExecuteAsync(httpContext);
        return true;
    }
}
