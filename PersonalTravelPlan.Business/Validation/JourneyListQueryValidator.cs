using System.Globalization;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Errors;
using PersonalTravelPlan.Data.Enums;
using PersonalTravelPlan.Data.Queries;

namespace PersonalTravelPlan.Business.Validation;

internal static class JourneyListQueryValidator {
    internal static JourneyListCriteria ValidateAndBuildCriteria(JourneyListRequest request) {
        var errors = new Dictionary<string, string>();
        JourneyStatus? status = null;
        if (request.Status is string statusText) {
            if (JourneyValidationRules.TryResolveEnum(statusText, out JourneyStatus parsedStatus)) {
                status = parsedStatus;
            } else {
                errors.Add(nameof(request.Status), JourneyValidationRules.InvalidStatusMessage);
            }
        }

        if (!JourneyValidationRules.TryResolveEnum(request.SortBy, out JourneySortField sortBy)) {
            errors.Add(nameof(request.SortBy), ErrorMessages.INVALID_JOURNEY_SORT_FIELD);
        }

        bool sortDescending = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        if (!sortDescending && !string.Equals(request.SortDirection, "asc", StringComparison.OrdinalIgnoreCase)) {
            errors.Add(nameof(request.SortDirection), ErrorMessages.INVALID_SORT_DIRECTION);
        }

        if (request.Page < 1) {
            errors.Add(nameof(request.Page), ErrorMessages.INVALID_PAGE_NUMBER);
        }

        if (request.PageSize is < JourneyListRequest.MIN_PAGE_SIZE or > JourneyListRequest.MAX_PAGE_SIZE) {
            errors.Add(nameof(request.PageSize), string.Format(
                CultureInfo.InvariantCulture, ErrorMessages.INVALID_PAGE_SIZE,
                JourneyListRequest.MIN_PAGE_SIZE, JourneyListRequest.MAX_PAGE_SIZE));
        }

        if (request.CountryId is <= 0) {
            errors.Add(nameof(request.CountryId), ErrorMessages.INVALID_INPUT_VALUE);
        }

        if (request.CurrencyId is <= 0) {
            errors.Add(nameof(request.CurrencyId), ErrorMessages.INVALID_INPUT_VALUE);
        }

        if (request.AmountFrom is decimal amountFrom && !JourneyValidationRules.IsValidAmount(amountFrom)) {
            errors.Add(nameof(request.AmountFrom), JourneyValidationRules.InvalidAmountMessage);
        }

        if (request.AmountTo is decimal amountTo && !JourneyValidationRules.IsValidAmount(amountTo)) {
            errors.Add(nameof(request.AmountTo), JourneyValidationRules.InvalidAmountMessage);
        }

        if (request.AmountFrom > request.AmountTo) {
            errors.TryAdd(nameof(request.AmountTo), ErrorMessages.INVALID_FILTER_RANGE);
        }

        if (request.StartDateFrom > request.StartDateTo) {
            errors.Add(nameof(request.StartDateTo), ErrorMessages.INVALID_FILTER_RANGE);
        }

        if (request.EndDateFrom > request.EndDateTo) {
            errors.Add(nameof(request.EndDateTo), ErrorMessages.INVALID_FILTER_RANGE);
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
}
