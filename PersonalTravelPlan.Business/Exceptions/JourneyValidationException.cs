using System.Net;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Business.Validation;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyValidationException : BusinessException {
    public JourneyValidationException(IReadOnlyDictionary<string, FieldValidationError> errors)
        : base(
            HttpStatusCode.UnprocessableEntity,
            ProblemTypes.VALIDATION_FAILED,
            nameof(ApiMessages.ValidationFailed),
            "Journey validation failed.",
            errors: errors) {
    }
}
