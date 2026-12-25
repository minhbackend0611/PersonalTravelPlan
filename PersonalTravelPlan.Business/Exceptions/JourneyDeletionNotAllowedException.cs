using System.Net;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyDeletionNotAllowedException : BusinessException {
    public JourneyDeletionNotAllowedException(int journeyId, JourneyStatus status)
        : base(
            HttpStatusCode.Conflict,
            ProblemTypes.JOURNEY_DELETION_NOT_ALLOWED,
            nameof(ApiMessages.JourneyDeletionNotAllowed),
            $"Journey {journeyId} cannot be deleted because its status is {status}.",
            detailKey: nameof(ApiMessages.JourneyDeletionNotAllowedDetail)) {
    }
}
