using System.Net;
using PersonalTravelPlan.Business.Errors;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyListQueryException : BusinessException {
    public JourneyListQueryException(IReadOnlyDictionary<string, string> errors)
        : base(
            HttpStatusCode.BadRequest,
            ErrorMessages.VALIDATION_FAILED,
            "Journey list query is invalid.",
            errors: errors) {
    }
}
