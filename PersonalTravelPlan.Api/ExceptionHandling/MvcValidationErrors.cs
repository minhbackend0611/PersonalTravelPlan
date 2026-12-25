using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Api.ExceptionHandling;

internal sealed class MvcValidationErrors {
    internal const string MISSING_BODY_MARKER = nameof(ApiMessages.RequestBodyRequired);

    private readonly Dictionary<string, ApiFieldError> m_errors = new();

    internal string Register(ApiFieldError error) {
        // MVC stores only a string in ModelState, so use a request-local lookup key.
        string key = Guid.NewGuid().ToString("N");
        m_errors.Add(key, error);
        return key;
    }

    internal ApiFieldError? Find(string key) {
        return m_errors.GetValueOrDefault(key);
    }
}
