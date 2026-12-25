using System.Net;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Errors;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class InvalidBulkDeleteJourneyIdsException : BusinessException {
    public InvalidBulkDeleteJourneyIdsException()
        : base(
            HttpStatusCode.BadRequest,
            ErrorMessages.VALIDATION_FAILED,
            "Bulk deletion requires a non-empty list of positive journey IDs.",
            errors: new Dictionary<string, string> {
                [nameof(BulkDeleteJourneysRequest.JourneyIds)] = ErrorMessages.INVALID_BULK_DELETE_JOURNEY_IDS
            }) {
    }
}
