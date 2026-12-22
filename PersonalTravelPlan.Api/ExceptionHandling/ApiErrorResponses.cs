using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Localization;
using Microsoft.Net.Http.Headers;
using PersonalTravelPlan.Api.Localization;

namespace PersonalTravelPlan.Api.ExceptionHandling;

internal static class ApiErrorResponses {
    internal static void LocalizeInputErrors(ActionContext context) {
        var messages = context.HttpContext.RequestServices
            .GetRequiredService<IStringLocalizer<ApiMessages>>();

        foreach (var entry in context.ModelState.Values) {
            for (int index = 0; index < entry.Errors.Count; index++) {
                var error = entry.Errors[index];

                if (error.Exception != null && string.IsNullOrEmpty(error.ErrorMessage)) {
                    entry.Errors[index] = new ModelError(messages["InvalidInputValue"]);
                }
            }
        }
    }

    internal static void LocalizeProblemDetails(ProblemDetailsContext context) {
        var messages = context.HttpContext.RequestServices
            .GetRequiredService<IStringLocalizer<ApiMessages>>();
        var problem = context.ProblemDetails;

        if (problem is HttpValidationProblemDetails) {
            problem.Title = messages["ValidationFailed"];
        } else {
            switch (problem.Status) {
                case StatusCodes.Status400BadRequest:
                    problem.Title = messages["BadRequest"];
                    break;
                case StatusCodes.Status404NotFound:
                    problem.Title = messages["NotFound"];
                    break;
                case StatusCodes.Status412PreconditionFailed:
                    problem.Title = messages["JourneyVersionMismatch"];
                    break;
                case StatusCodes.Status415UnsupportedMediaType:
                    problem.Title = messages["UnsupportedMediaType"];
                    break;
                case StatusCodes.Status428PreconditionRequired:
                    problem.Title = messages["PreconditionRequired"];
                    problem.Detail = messages["JourneyIfMatchRequired"];
                    break;
                case StatusCodes.Status500InternalServerError:
                    problem.Title = messages["InternalServerError"];
                    problem.Detail = messages["UnexpectedError"];
                    break;
                default:
                    return;
            }
        }

        var headers = context.HttpContext.Response.Headers;
        headers.ContentLanguage = CultureInfo.CurrentUICulture.Name;

        var varyHeaders = headers.GetCommaSeparatedValues(HeaderNames.Vary);
        bool variesByLanguage = varyHeaders.Contains(HeaderNames.AcceptLanguage, StringComparer.OrdinalIgnoreCase)
            || varyHeaders.Contains("*", StringComparer.Ordinal);

        if (!variesByLanguage) {
            headers.AppendCommaSeparatedValues(HeaderNames.Vary, HeaderNames.AcceptLanguage);
        }
    }
}
