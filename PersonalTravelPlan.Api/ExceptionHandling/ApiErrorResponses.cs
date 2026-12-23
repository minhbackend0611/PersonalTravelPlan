using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Localization;
using Microsoft.Net.Http.Headers;
using PersonalTravelPlan.Api.Localization;

namespace PersonalTravelPlan.Api.ExceptionHandling;

internal static class ApiErrorResponses {
    private static readonly IReadOnlyDictionary<int, string> s_statusTitleKeys = new Dictionary<int, string> {
        [StatusCodes.Status400BadRequest] = "BadRequest",
        [StatusCodes.Status404NotFound] = "NotFound",
        [StatusCodes.Status415UnsupportedMediaType] = "UnsupportedMediaType"
    };

    internal static string? GetStatusTitleKey(int statusCode) {
        return s_statusTitleKeys.GetValueOrDefault(statusCode);
    }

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
        if (context.Exception is not null) {
            // The exception handlers already prepare localized problem details.
            return;
        }

        var problem = context.ProblemDetails;
        string? titleKey = problem is HttpValidationProblemDetails
            ? "ValidationFailed"
            : GetStatusTitleKey(problem.Status.GetValueOrDefault());

        if (titleKey is null) {
            return;
        }

        var messages = context.HttpContext.RequestServices
            .GetRequiredService<IStringLocalizer<ApiMessages>>();
        problem.Title = messages[titleKey];
        ApplyLanguageHeaders(context.HttpContext);
    }

    internal static void ApplyLanguageHeaders(HttpContext httpContext) {
        var headers = httpContext.Response.Headers;
        headers.ContentLanguage = CultureInfo.CurrentUICulture.Name;

        var varyHeaders = headers.GetCommaSeparatedValues(HeaderNames.Vary);
        bool variesByLanguage = varyHeaders.Contains(HeaderNames.AcceptLanguage, StringComparer.OrdinalIgnoreCase)
            || varyHeaders.Contains("*", StringComparer.Ordinal);

        if (!variesByLanguage) {
            headers.AppendCommaSeparatedValues(HeaderNames.Vary, HeaderNames.AcceptLanguage);
        }
    }
}
