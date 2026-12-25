using System.Net;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyVersionMismatchException : BusinessException {
    public JourneyVersionMismatchException(Exception innerException)
        : base(
            HttpStatusCode.Conflict,
            ProblemTypes.JOURNEY_VERSION_CONFLICT,
            nameof(ApiMessages.JourneyVersionMismatch),
            "At least one journey changed during bulk deletion.",
            detailKey: nameof(ApiMessages.JourneyVersionMismatchDetail),
            innerException: innerException) {
    }

    public JourneyVersionMismatchException(int journeyId, Exception? innerException = null)
        : base(
            HttpStatusCode.Conflict,
            ProblemTypes.JOURNEY_VERSION_CONFLICT,
            nameof(ApiMessages.JourneyVersionMismatch),
            $"The version of journey {journeyId} no longer matches.",
            detailKey: nameof(ApiMessages.JourneyVersionMismatchDetail),
            innerException: innerException) {
    }
}
