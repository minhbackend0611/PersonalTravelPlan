using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Localization;
using Microsoft.Net.Http.Headers;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Business.Validation;

namespace PersonalTravelPlan.Api.ExceptionHandling;

internal static class ApiErrorResponses {
    internal static string LocalizeValidationMessage(
        IStringLocalizer<ApiMessages> messages,
        FieldValidationError error) {
        string key = error.MessageKey;
        if (key == nameof(ApiMessages.InvalidAmount)) {
            return messages[key, error.Params["maxIntegerDigits"], error.Params["maxFractionDigits"]].Value;
        }

        if (key == nameof(ApiMessages.InvalidJourneyStatus)) {
            return messages[key, FormatJourneyStatusList(messages, (string[])error.Params["allowedValues"])].Value;
        }

        if (key == nameof(ApiMessages.InvalidPageSize)) {
            return messages[key, error.Params["min"], error.Params["max"]].Value;
        }

        return messages[key].Value;
    }

    private static string FormatJourneyStatusList(IStringLocalizer<ApiMessages> messages, string[] names) {
        if (names.Length == 1) {
            return names[0];
        }

        string listKey = names.Length == 2
            ? nameof(ApiMessages.JourneyStatusPair)
            : nameof(ApiMessages.JourneyStatusList);
        return messages[listKey, string.Join(", ", names[..^1]), names[^1]].Value;
    }

    internal static string ToJsonFieldName(string field) {
        string path = field.StartsWith("$.", StringComparison.Ordinal) ? field[2..] : field;
        return string.Join('.', path.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
    }

    internal static void LocalizeProblemDetails(ProblemDetailsContext context) {
        var messages = context.HttpContext.RequestServices
            .GetRequiredService<IStringLocalizer<ApiMessages>>();
        var problem = context.ProblemDetails;

        if (problem.Type == ProblemTypes.VALIDATION_FAILED) {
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
