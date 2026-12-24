using System.Net;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyValidationException : BusinessException {
    public JourneyValidationException(IReadOnlyDictionary<string, string> errors)
        : base(
            HttpStatusCode.UnprocessableEntity,
            nameof(ApiMessages.ValidationFailed),
            "Journey validation failed.",
            errors: errors) {
    }
}
