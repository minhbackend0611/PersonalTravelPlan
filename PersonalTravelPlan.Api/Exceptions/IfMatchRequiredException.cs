namespace PersonalTravelPlan.Api.Exceptions;

internal sealed class IfMatchRequiredException : Exception {
    public IfMatchRequiredException()
        : base("If-Match is required to update a journey.") {
    }
}
