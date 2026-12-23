namespace PersonalTravelPlan.Api.Exceptions;

internal sealed class InvalidIfMatchException : Exception {
    public InvalidIfMatchException()
        : base("If-Match must contain one or more explicit entity tags.") {
    }
}
