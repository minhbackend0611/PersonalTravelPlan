using System.Net;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyListQueryException : BusinessException {
    public JourneyListQueryException(IReadOnlyDictionary<string, string> errors)
        : base(
            HttpStatusCode.BadRequest,
            nameof(ApiMessages.ValidationFailed),
            "Journey list query is invalid.",
            errors: errors) {
    }
}
