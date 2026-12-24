using PersonalTravelPlan.Business.DTOs;

namespace PersonalTravelPlan.Api.Responses;

internal static class ApiResponse {
    internal static ApiResponse<T> From<T>(T data) {
        return new ApiResponse<T>(data, Metadata: null);
    }

    internal static ApiResponse<IReadOnlyList<T>> FromPage<T>(PagedResult<T> result) {
        var pagination = new PaginationMetadata(result.Page, result.PageSize, result.TotalCount, result.TotalPages);
        return new ApiResponse<IReadOnlyList<T>>(result.Items, new ApiResponseMetadata(pagination));
    }
}
