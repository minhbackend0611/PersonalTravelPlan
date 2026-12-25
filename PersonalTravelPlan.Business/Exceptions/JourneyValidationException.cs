using System.Net;
using PersonalTravelPlan.Business.Errors;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyValidationException : BusinessException {
    public JourneyValidationException(IReadOnlyDictionary<string, string> errors)
        : base(
            HttpStatusCode.UnprocessableEntity,
            ErrorMessages.VALIDATION_FAILED,
            "Journey validation failed.",
            errors: errors) {
    }
}
