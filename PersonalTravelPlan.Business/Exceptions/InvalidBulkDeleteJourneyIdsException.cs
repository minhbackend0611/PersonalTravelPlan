using System.Net;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class InvalidBulkDeleteJourneyIdsException : BusinessException {
    public InvalidBulkDeleteJourneyIdsException()
        : base(
            HttpStatusCode.BadRequest,
            nameof(ApiMessages.ValidationFailed),
            "Bulk deletion requires a non-empty list of positive journey IDs.",
            errors: new Dictionary<string, string> {
                [nameof(BulkDeleteJourneysRequest.JourneyIds)] = nameof(ApiMessages.InvalidBulkDeleteJourneyIds)
            }) {
    }
}
