using PersonalTravelPlan.Api.Exceptions;
using PersonalTravelPlan.Business.Exceptions;

namespace PersonalTravelPlan.Api.ExceptionHandling;

internal static class ExceptionProblemMappings {
    private const string PROBLEM_TYPE_PREFIX = "urn:personaltravelplan:problem:";

    private static readonly IReadOnlyDictionary<Type, Func<Exception, ApiProblem?>> s_mappings = new[] {
        Map<JourneyListQueryException>(exception => new ApiProblem(
            StatusCodes.Status400BadRequest,
            PROBLEM_TYPE_PREFIX + "invalid-request",
            FieldErrorKeys: exception.Errors)),
        Map<JourneyValidationException>(exception => new ApiProblem(
            StatusCodes.Status422UnprocessableEntity,
            PROBLEM_TYPE_PREFIX + "journey-validation-failed",
            FieldErrorKeys: exception.Errors)),
        Map<JourneyNotFoundException>(_ => new ApiProblem(
            StatusCodes.Status404NotFound,
            PROBLEM_TYPE_PREFIX + "journey-not-found")),
        Map<CountryNotFoundException>(_ => new ApiProblem(
            StatusCodes.Status404NotFound,
            PROBLEM_TYPE_PREFIX + "country-not-found",
            DetailKey: "CountryNotFound")),
        Map<JourneyVersionMismatchException>(_ => new ApiProblem(
            StatusCodes.Status412PreconditionFailed,
            PROBLEM_TYPE_PREFIX + "journey-version-mismatch",
            TitleKey: "JourneyVersionMismatch")),
        Map<IfMatchRequiredException>(_ => new ApiProblem(
            StatusCodes.Status428PreconditionRequired,
            PROBLEM_TYPE_PREFIX + "if-match-required",
            TitleKey: "PreconditionRequired",
            DetailKey: "JourneyIfMatchRequired")),
        Map<InvalidIfMatchException>(_ => new ApiProblem(
            StatusCodes.Status400BadRequest,
            PROBLEM_TYPE_PREFIX + "invalid-if-match")),
        Map<BadHttpRequestException>(MapBadHttpRequest)
    }.ToDictionary(mapping => mapping.Key, mapping => mapping.Value);

    internal static ApiProblem? Find(Exception exception) {
        for (Type? type = exception.GetType(); type != null; type = type.BaseType) {
            if (s_mappings.TryGetValue(type, out var mapping)) {
                return mapping(exception);
            }
        }

        return null;
    }

    private static KeyValuePair<Type, Func<Exception, ApiProblem?>> Map<TException>(
        Func<TException, ApiProblem?> mapping) where TException : Exception {
        return new KeyValuePair<Type, Func<Exception, ApiProblem?>>(
            typeof(TException),
            exception => mapping((TException)exception));
    }

    private static ApiProblem? MapBadHttpRequest(BadHttpRequestException exception) {
        return exception.StatusCode is >= StatusCodes.Status400BadRequest and < StatusCodes.Status500InternalServerError
            ? new ApiProblem(exception.StatusCode)
            : null;
    }
}
