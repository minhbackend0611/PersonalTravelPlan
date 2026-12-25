using System.Text.Json;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Data.Enums;
using PersonalTravelPlan.Data.Queries;

namespace PersonalTravelPlan.Business.Validation;

internal static class JourneyListQueryValidator {
    private const string ASCENDING = "asc";
    private const string DESCENDING = "desc";

    internal static JourneyListCriteria ValidateAndBuildCriteria(JourneyListRequest request) {
        var errors = new Dictionary<string, FieldValidationError>();
        JourneyStatus? status = null;
        if (request.Status is string statusText) {
            if (JourneyValidationRules.TryResolveEnum(statusText, out JourneyStatus parsedStatus)) {
                status = parsedStatus;
            } else {
                errors.Add(nameof(request.Status), JourneyValidationRules.InvalidStatus());
            }
        }

        if (!JourneyValidationRules.TryResolveEnum(request.SortBy, out JourneySortField sortBy)) {
            errors.Add(nameof(request.SortBy), new(
                FieldErrorCodes.INVALID_CHOICE,
                nameof(ApiMessages.InvalidJourneySortField),
                new Dictionary<string, object> {
                    ["allowedValues"] = Enum.GetNames<JourneySortField>()
                        .Select(JsonNamingPolicy.CamelCase.ConvertName).ToArray()
                }));
        }

        bool sortDescending = string.Equals(request.SortDirection, DESCENDING, StringComparison.OrdinalIgnoreCase);
        if (!sortDescending && !string.Equals(request.SortDirection, ASCENDING, StringComparison.OrdinalIgnoreCase)) {
            errors.Add(nameof(request.SortDirection), new(
                FieldErrorCodes.INVALID_CHOICE,
                nameof(ApiMessages.InvalidSortDirection),
                new Dictionary<string, object> { ["allowedValues"] = new[] { ASCENDING, DESCENDING } }));
        }

        if (request.Page < 1) {
            errors.Add(nameof(request.Page), BelowMinimum(nameof(ApiMessages.InvalidPageNumber)));
        }

        if (request.PageSize is < JourneyListRequest.MIN_PAGE_SIZE or > JourneyListRequest.MAX_PAGE_SIZE) {
            errors.Add(nameof(request.PageSize), new(
                FieldErrorCodes.OUT_OF_RANGE,
                nameof(ApiMessages.InvalidPageSize),
                new Dictionary<string, object> {
                    ["min"] = JourneyListRequest.MIN_PAGE_SIZE,
                    ["max"] = JourneyListRequest.MAX_PAGE_SIZE
                }));
        }

        if (request.CountryId is <= 0) {
            errors.Add(nameof(request.CountryId), BelowMinimum(nameof(ApiMessages.InvalidInputValue)));
        }

        if (request.CurrencyId is <= 0) {
            errors.Add(nameof(request.CurrencyId), BelowMinimum(nameof(ApiMessages.InvalidInputValue)));
        }

        if (request.AmountFrom is decimal amountFrom && !JourneyValidationRules.IsValidAmount(amountFrom)) {
            errors.Add(nameof(request.AmountFrom), JourneyValidationRules.InvalidAmount());
        }

        if (request.AmountTo is decimal amountTo && !JourneyValidationRules.IsValidAmount(amountTo)) {
            errors.Add(nameof(request.AmountTo), JourneyValidationRules.InvalidAmount());
        }

        if (request.AmountFrom > request.AmountTo) {
            errors.TryAdd(nameof(request.AmountTo), ReversedRange(nameof(request.AmountFrom)));
        }

        if (request.StartDateFrom > request.StartDateTo) {
            errors.Add(nameof(request.StartDateTo), ReversedRange(nameof(request.StartDateFrom)));
        }

        if (request.EndDateFrom > request.EndDateTo) {
            errors.Add(nameof(request.EndDateTo), ReversedRange(nameof(request.EndDateFrom)));
        }

        if (errors.Count > 0) {
            throw new JourneyListQueryException(errors);
        }

        return new JourneyListCriteria {
            Search = request.Search?.Trim(),
            Status = status,
            CountryId = request.CountryId,
            CurrencyId = request.CurrencyId,
            AmountFrom = request.AmountFrom,
            AmountTo = request.AmountTo,
            StartDateFrom = request.StartDateFrom,
            StartDateTo = request.StartDateTo,
            EndDateFrom = request.EndDateFrom,
            EndDateTo = request.EndDateTo,
            SortBy = sortBy,
            SortDescending = sortDescending,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    private static FieldValidationError BelowMinimum(string messageKey) {
        return new FieldValidationError(
            FieldErrorCodes.OUT_OF_RANGE,
            messageKey,
            new Dictionary<string, object> { ["min"] = 1 });
    }

    private static FieldValidationError ReversedRange(string lowerBoundField) {
        return new FieldValidationError(
            FieldErrorCodes.INVALID_FILTER_RANGE,
            nameof(ApiMessages.InvalidFilterRange),
            new Dictionary<string, object> { ["lowerBoundField"] = JsonNamingPolicy.CamelCase.ConvertName(lowerBoundField) });
    }
}
