using System.Net;
using PersonalTravelPlan.Business.Errors;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyVersionMismatchException : BusinessException {
    public JourneyVersionMismatchException(Exception innerException)
        : base(
            HttpStatusCode.Conflict,
            ErrorMessages.JOURNEY_VERSION_MISMATCH,
            "At least one journey changed during bulk deletion.",
            detail: ErrorMessages.JOURNEY_VERSION_MISMATCH_DETAIL,
            innerException: innerException) {
    }

    public JourneyVersionMismatchException(int journeyId, Exception? innerException = null)
        : base(
            HttpStatusCode.Conflict,
            ErrorMessages.JOURNEY_VERSION_MISMATCH,
            $"The version of journey {journeyId} no longer matches.",
            detail: ErrorMessages.JOURNEY_VERSION_MISMATCH_DETAIL,
            innerException: innerException) {
    }
}
