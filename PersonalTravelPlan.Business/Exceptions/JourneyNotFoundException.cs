using System.Net;
using PersonalTravelPlan.Business.Errors;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyNotFoundException : BusinessException {
    public JourneyNotFoundException(int journeyId)
        : base(
            HttpStatusCode.NotFound,
            ErrorMessages.NOT_FOUND,
            $"Journey {journeyId} was not found.",
            detail: ErrorMessages.JOURNEY_NOT_FOUND) {
        JourneyId = journeyId;
    }

    public int JourneyId {
        get;
    }
}
