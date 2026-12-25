using System.Net;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyNotFoundException : BusinessException {
    public JourneyNotFoundException(int journeyId)
        : base(
            HttpStatusCode.NotFound,
            ProblemTypes.JOURNEY_NOT_FOUND,
            nameof(ApiMessages.NotFound),
            $"Journey {journeyId} was not found.",
            detailKey: nameof(ApiMessages.JourneyNotFound)) {
        JourneyId = journeyId;
    }

    public int JourneyId {
        get;
    }
}
