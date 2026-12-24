namespace PersonalTravelPlan.Api.Responses;

internal sealed record ApiResponse<T>(T Data, ApiResponseMetadata? Metadata);
