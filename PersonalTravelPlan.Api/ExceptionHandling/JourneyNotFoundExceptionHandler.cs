using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Business.Exceptions;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class JourneyNotFoundExceptionHandler : ExceptionHandler<JourneyNotFoundException> {
    private readonly IStringLocalizer<ApiMessages> m_messages;

    public JourneyNotFoundExceptionHandler(IStringLocalizer<ApiMessages> messages) {
        m_messages = messages;
    }

    protected override async ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        JourneyNotFoundException exception,
        CancellationToken cancellationToken) {
        var result = Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: m_messages[nameof(ApiMessages.NotFound)],
            detail: m_messages[nameof(ApiMessages.JourneyNotFound)]);

        await result.ExecuteAsync(httpContext);
        return true;
    }
}
