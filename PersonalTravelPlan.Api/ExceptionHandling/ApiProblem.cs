namespace PersonalTravelPlan.Api.ExceptionHandling;

internal sealed record ApiProblem(
    int StatusCode,
    string Type = "about:blank",
    string? TitleKey = null,
    string? DetailKey = null,
    IReadOnlyDictionary<string, string>? FieldErrorKeys = null);
