using System.Net;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Business.Validation;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyListQueryException : BusinessException {
    public JourneyListQueryException(IReadOnlyDictionary<string, FieldValidationError> errors)
        : base(
            HttpStatusCode.BadRequest,
            ProblemTypes.VALIDATION_FAILED,
            nameof(ApiMessages.ValidationFailed),
            "Journey list query is invalid.",
            errors: errors) {
    }
}
