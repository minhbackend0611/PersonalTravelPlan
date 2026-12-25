namespace PersonalTravelPlan.Api.ExceptionHandling;

internal sealed record ApiFieldError(
    string Code,
    IReadOnlyDictionary<string, object> Params,
    string Message);
