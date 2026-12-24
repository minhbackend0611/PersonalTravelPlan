namespace PersonalTravelPlan.Api.Responses;

internal sealed record PaginationMetadata(int Page, int PageSize, int TotalCount, int TotalPages);
