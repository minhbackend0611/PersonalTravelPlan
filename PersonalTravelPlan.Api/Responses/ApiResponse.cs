namespace PersonalTravelPlan.Api.Responses;

internal sealed class ApiResponse<T>(T data, ApiResponseMetadata? metadata = null) {
    public bool Success => true;

    public T Data {
        get;
    } = data;

    public ApiResponseMetadata? Metadata {
        get;
    } = metadata;
}
