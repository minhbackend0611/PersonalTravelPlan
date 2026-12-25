namespace PersonalTravelPlan.Business.Exceptions;

public static class ProblemTypes {
    private const string PREFIX = "urn:personaltravelplan:problem:";

    public const string VALIDATION_FAILED = PREFIX + "validation-failed";
    public const string REQUEST_BODY_REQUIRED = PREFIX + "request-body-required";
    public const string INVALID_REQUEST_BODY = PREFIX + "invalid-request-body";
    public const string JOURNEY_NOT_FOUND = PREFIX + "journey-not-found";
    public const string COUNTRY_NOT_FOUND = PREFIX + "country-not-found";
    public const string ROUTE_NOT_FOUND = PREFIX + "route-not-found";
    public const string METHOD_NOT_ALLOWED = PREFIX + "method-not-allowed";
    public const string JOURNEY_DELETION_NOT_ALLOWED = PREFIX + "journey-deletion-not-allowed";
    public const string JOURNEY_VERSION_CONFLICT = PREFIX + "journey-version-conflict";
    public const string UNSUPPORTED_MEDIA_TYPE = PREFIX + "unsupported-media-type";
    public const string REQUEST_REJECTED = PREFIX + "request-rejected";
    public const string INTERNAL_SERVER_ERROR = PREFIX + "internal-server-error";
}
