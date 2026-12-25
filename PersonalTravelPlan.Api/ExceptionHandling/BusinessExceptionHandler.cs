using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Api.ExceptionHandling;

public sealed class BusinessExceptionHandler : ExceptionHandler<BusinessException> {
    private readonly IStringLocalizer<ApiMessages> m_messages;

    public BusinessExceptionHandler(IStringLocalizer<ApiMessages> messages) {
        m_messages = messages;
    }

    protected override async ValueTask<bool> HandleAsync(
        HttpContext httpContext,
        BusinessException exception,
        CancellationToken cancellationToken) {
        var result = CreateBusinessError(exception);
        await result.ExecuteAsync(httpContext);
        return true;
    }

    private IResult CreateBusinessError(BusinessException exception) {
        int statusCode = (int)exception.StatusCode;
        string title = m_messages[exception.TitleKey];
        string? detail = exception.DetailKey is { } detailKey ? m_messages[detailKey].Value : null;

        if (exception.Errors.Count == 0) {
            return Results.Problem(statusCode: statusCode, title: title, detail: detail, type: exception.ProblemType);
        }

        var errors = exception.Errors.ToDictionary(
            error => ApiErrorResponses.ToJsonFieldName(error.Key),
            error => new[] { new ApiFieldError(
                error.Value.Code, error.Value.Params, ApiErrorResponses.LocalizeValidationMessage(m_messages, error.Value)) });
        return Results.Problem(
            statusCode: statusCode,
            title: title,
            detail: detail,
            type: exception.ProblemType,
            extensions: new Dictionary<string, object?> { ["errors"] = errors });
    }
}
