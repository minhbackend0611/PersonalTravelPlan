using System.Collections.ObjectModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Business.Validation;

namespace PersonalTravelPlan.Api.ExceptionHandling;

internal static class MvcErrorResponse {
    internal static IActionResult Create(ActionContext context) {
        var services = context.HttpContext.RequestServices;
        var messages = services.GetRequiredService<IStringLocalizer<ApiMessages>>();
        var validationErrors = services.GetRequiredService<MvcValidationErrors>();
        var problemFactory = services.GetRequiredService<ProblemDetailsFactory>();
        var metadataProvider = services.GetRequiredService<IModelMetadataProvider>();
        var parameters = context.ActionDescriptor.Parameters;
        var propertyNames = parameters
            .SelectMany(parameter => metadataProvider.GetMetadataForType(parameter.ParameterType).Properties)
            .Select(property => property.PropertyName)
            .OfType<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToDictionary(name => name, StringComparer.OrdinalIgnoreCase);
        var bodyParameters = parameters
            .Where(parameter => parameter.BindingInfo?.BindingSource == BindingSource.Body)
            .Select(parameter => parameter.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var errors = new Dictionary<string, List<ApiFieldError>>();
        string? invalidBodyMessage = null;
        bool missingBody = false;
        bool invalidBodyParameter = false;

        foreach (var entry in context.ModelState) {
            foreach (var modelError in entry.Value.Errors) {
                string rawMessage = modelError.ErrorMessage;
                if (rawMessage == MvcValidationErrors.MISSING_BODY_MARKER) {
                    missingBody = true;
                    continue;
                }

                var error = validationErrors.Find(rawMessage) ?? new ApiFieldError(
                    FieldErrorCodes.INVALID_VALUE,
                    ReadOnlyDictionary<string, object>.Empty,
                    rawMessage.Length == 0 ? messages[nameof(ApiMessages.InvalidInputValue)].Value : rawMessage);

                if (bodyParameters.Contains(entry.Key)) {
                    // MVC may also flag the body parameter when deserialization fails on a specific field.
                    invalidBodyParameter = true;
                    continue;
                }

                if (entry.Key is "" or "$") {
                    invalidBodyMessage ??= error.Message;
                    continue;
                }

                string field = entry.Key.StartsWith("$.", StringComparison.Ordinal) ? entry.Key[2..] : entry.Key;
                int separator = field.IndexOf('.');
                if (separator >= 0 && parameters.Any(parameter =>
                    string.Equals(parameter.Name, field[..separator], StringComparison.OrdinalIgnoreCase))) {
                    field = field[(separator + 1)..];
                }

                int pathSeparator = field.IndexOfAny(['.', '[']);
                string propertyName = pathSeparator < 0 ? field : field[..pathSeparator];
                if (propertyNames.TryGetValue(propertyName, out string? declaredName)) {
                    field = declaredName + field[propertyName.Length..];
                }

                field = ApiErrorResponses.ToJsonFieldName(field);
                if (!errors.TryGetValue(field, out var fieldErrors)) {
                    fieldErrors = [];
                    errors.Add(field, fieldErrors);
                }

                fieldErrors.Add(error);
            }
        }

        int status = StatusCodes.Status400BadRequest;
        ProblemDetails problem;
        if (missingBody || (invalidBodyParameter && invalidBodyMessage is null && errors.Count == 0)) {
            problem = problemFactory.CreateProblemDetails(context.HttpContext, status,
                type: ProblemTypes.REQUEST_BODY_REQUIRED,
                detail: messages[nameof(ApiMessages.RequestBodyRequired)]);
        } else if (invalidBodyMessage is not null) {
            problem = problemFactory.CreateProblemDetails(context.HttpContext, status,
                type: bodyParameters.Count > 0 ? ProblemTypes.INVALID_REQUEST_BODY : ProblemTypes.REQUEST_REJECTED,
                detail: invalidBodyMessage);
        } else if (errors.Count > 0) {
            problem = problemFactory.CreateProblemDetails(context.HttpContext, status, type: ProblemTypes.VALIDATION_FAILED);
            problem.Extensions["errors"] = errors;
        } else {
            problem = problemFactory.CreateProblemDetails(context.HttpContext, status, type: ProblemTypes.REQUEST_REJECTED);
        }

        var result = new BadRequestObjectResult(problem);
        result.ContentTypes.Add("application/problem+json");
        result.ContentTypes.Add("application/problem+xml");
        return result;
    }
}
