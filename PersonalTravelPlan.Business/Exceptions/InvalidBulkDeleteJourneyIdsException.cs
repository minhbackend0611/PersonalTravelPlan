using System.Net;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Business.Validation;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class InvalidBulkDeleteJourneyIdsException : BusinessException {
    public InvalidBulkDeleteJourneyIdsException()
        : base(
            HttpStatusCode.BadRequest,
            ProblemTypes.VALIDATION_FAILED,
            nameof(ApiMessages.ValidationFailed),
            "Bulk deletion requires a non-empty list of positive journey IDs.",
            errors: new Dictionary<string, FieldValidationError> {
                [nameof(BulkDeleteJourneysRequest.JourneyIds)] = new(
                    FieldErrorCodes.INVALID_BULK_DELETE_IDS,
                    nameof(ApiMessages.InvalidBulkDeleteJourneyIds),
                    new Dictionary<string, object> { ["minItems"] = 1, ["minId"] = 1 })
            }) {
    }
}
