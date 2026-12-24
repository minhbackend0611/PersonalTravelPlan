using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Business.Exceptions;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class CountryNotFoundExceptionHandler : ExceptionHandler<CountryNotFoundException> {
    private readonly IStringLocalizer<ApiMessages> m_messages;

    public CountryNotFoundExceptionHandler(IStringLocalizer<ApiMessages> messages) {
        m_messages = messages;
    }

    protected override async ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        CountryNotFoundException exception,
        CancellationToken cancellationToken) {
        var result = Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: m_messages[nameof(ApiMessages.NotFound)],
            detail: m_messages[nameof(ApiMessages.CountryNotFound)]);

        await result.ExecuteAsync(httpContext);
        return true;
    }
}
