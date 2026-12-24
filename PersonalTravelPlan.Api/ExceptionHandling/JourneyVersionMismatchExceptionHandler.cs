using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class JourneyVersionMismatchExceptionHandler : ExceptionHandler<JourneyVersionMismatchException> {
    private readonly IStringLocalizer<ApiMessages> m_messages;

    public JourneyVersionMismatchExceptionHandler(IStringLocalizer<ApiMessages> messages) {
        m_messages = messages;
    }

    protected override async ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        JourneyVersionMismatchException exception,
        CancellationToken cancellationToken) {
        var result = Results.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: m_messages[nameof(ApiMessages.JourneyVersionMismatch)]);
        await result.ExecuteAsync(httpContext);
        return true;
    }
}
