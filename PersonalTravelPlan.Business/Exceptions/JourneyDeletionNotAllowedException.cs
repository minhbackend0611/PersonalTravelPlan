using System.Net;
using PersonalTravelPlan.Business.Errors;
using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyDeletionNotAllowedException : BusinessException {
    public JourneyDeletionNotAllowedException(int journeyId, JourneyStatus status)
        : base(
            HttpStatusCode.Conflict,
            ErrorMessages.JOURNEY_DELETION_NOT_ALLOWED,
            $"Journey {journeyId} cannot be deleted because its status is {status}.",
            detail: ErrorMessages.JOURNEY_DELETION_NOT_ALLOWED_DETAIL) {
    }
}
