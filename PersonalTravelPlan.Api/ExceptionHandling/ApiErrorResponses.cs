using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using PersonalTravelPlan.Business.Errors;

namespace PersonalTravelPlan.Api.ExceptionHandling;

internal static class ApiErrorResponses {
    internal static void NormalizeInputErrors(ActionContext context) {
        foreach (var entry in context.ModelState.Values) {
            for (int index = 0; index < entry.Errors.Count; index++) {
                var error = entry.Errors[index];

                if (error.Exception != null && string.IsNullOrEmpty(error.ErrorMessage)) {
                    entry.Errors[index] = new ModelError(ErrorMessages.INVALID_INPUT_VALUE);
                }
            }
        }
    }

    internal static void ApplyProblemMessages(ProblemDetailsContext context) {
        var problem = context.ProblemDetails;
        if (problem is HttpValidationProblemDetails) {
            problem.Title = ErrorMessages.VALIDATION_FAILED;
            return;
        }

        problem.Title = problem.Status switch {
            StatusCodes.Status400BadRequest => ErrorMessages.BAD_REQUEST,
            StatusCodes.Status404NotFound => ErrorMessages.NOT_FOUND,
            StatusCodes.Status405MethodNotAllowed => ErrorMessages.METHOD_NOT_ALLOWED,
            StatusCodes.Status415UnsupportedMediaType => ErrorMessages.UNSUPPORTED_MEDIA_TYPE,
            StatusCodes.Status500InternalServerError => ErrorMessages.INTERNAL_SERVER_ERROR,
            _ => problem.Title
        };
        if (problem.Status == StatusCodes.Status500InternalServerError) {
            problem.Detail = ErrorMessages.UNEXPECTED_ERROR;
        }
    }
}
