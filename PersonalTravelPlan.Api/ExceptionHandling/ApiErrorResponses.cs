using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Localization;
using Microsoft.Net.Http.Headers;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Api.ExceptionHandling;

internal static class ApiErrorResponses {
    internal static string LocalizeValidationMessage(
        IStringLocalizer<ApiMessages> messages,
        string key) {
        if (key == nameof(ApiMessages.InvalidAmount)) {
            return messages[key, JourneyLimits.AMOUNT_INTEGER_DIGITS, JourneyLimits.AMOUNT_SCALE].Value;
        }

        if (key == nameof(ApiMessages.InvalidJourneyStatus)) {
            return messages[key, FormatJourneyStatusList(messages)].Value;
        }

        if (key == nameof(ApiMessages.InvalidPageSize)) {
            return messages[key, JourneyListRequest.MIN_PAGE_SIZE, JourneyListRequest.MAX_PAGE_SIZE].Value;
        }

        return messages[key].Value;
    }

    private static string FormatJourneyStatusList(IStringLocalizer<ApiMessages> messages) {
        string[] names = Enum.GetNames<JourneyStatus>();
        if (names.Length == 1) {
            return names[0];
        }

        string listKey = names.Length == 2
            ? nameof(ApiMessages.JourneyStatusPair)
            : nameof(ApiMessages.JourneyStatusList);
        return messages[listKey, string.Join(", ", names[..^1]), names[^1]].Value;
    }

    internal static void LocalizeInputErrors(ActionContext context) {
        var messages = context.HttpContext.RequestServices
            .GetRequiredService<IStringLocalizer<ApiMessages>>();

        foreach (var entry in context.ModelState.Values) {
            for (int index = 0; index < entry.Errors.Count; index++) {
                var error = entry.Errors[index];

                if (error.Exception != null && string.IsNullOrEmpty(error.ErrorMessage)) {
                    entry.Errors[index] = new ModelError(messages[nameof(ApiMessages.InvalidInputValue)]);
                }
            }
        }
    }

    internal static void LocalizeProblemDetails(ProblemDetailsContext context) {
        var messages = context.HttpContext.RequestServices
            .GetRequiredService<IStringLocalizer<ApiMessages>>();
        var problem = context.ProblemDetails;

        if (problem is HttpValidationProblemDetails) {
            problem.Title = messages[nameof(ApiMessages.ValidationFailed)];
        } else {
            switch (problem.Status) {
                case StatusCodes.Status400BadRequest:
                    problem.Title = messages[nameof(ApiMessages.BadRequest)];
                    break;
                case StatusCodes.Status404NotFound:
                    problem.Title = messages[nameof(ApiMessages.NotFound)];
                    break;
                case StatusCodes.Status405MethodNotAllowed:
                    problem.Title = messages[nameof(ApiMessages.MethodNotAllowed)];
                    break;
                case StatusCodes.Status409Conflict:
                    break;
                case StatusCodes.Status415UnsupportedMediaType:
                    problem.Title = messages[nameof(ApiMessages.UnsupportedMediaType)];
                    break;
                case StatusCodes.Status500InternalServerError:
                    problem.Title = messages[nameof(ApiMessages.InternalServerError)];
                    problem.Detail = messages[nameof(ApiMessages.UnexpectedError)];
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
