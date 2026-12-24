using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Data.Enums;
using PersonalTravelPlan.Data.Queries;

namespace PersonalTravelPlan.Business.Validation;

internal static class JourneyListQueryValidator {
    private const string INVALID_FILTER_RANGE = nameof(ApiMessages.InvalidFilterRange);

    internal static JourneyListCriteria ValidateAndBuildCriteria(JourneyListRequest request) {
        var errors = JourneyValidationRules.GetAnnotationErrors(request);
        if (errors.Count > 0) {
            throw new JourneyListQueryException(errors);
        }

        JourneyStatus? status = null;
        if (request.Status is string statusText) {
            if (JourneyValidationRules.TryResolveEnum(statusText, out JourneyStatus parsedStatus)) {
                status = parsedStatus;
            } else {
                errors.Add(nameof(request.Status), nameof(ApiMessages.InvalidJourneyStatus));
            }
        }

        if (!JourneyValidationRules.TryResolveEnum(request.SortBy, out JourneySortField sortBy)) {
            errors.Add(nameof(request.SortBy), nameof(ApiMessages.InvalidJourneySortField));
        }

        bool sortDescending = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        if (!sortDescending && !string.Equals(request.SortDirection, "asc", StringComparison.OrdinalIgnoreCase)) {
            errors.Add(nameof(request.SortDirection), nameof(ApiMessages.InvalidSortDirection));
        }

        if (request.Page < 1) {
            errors.Add(nameof(request.Page), nameof(ApiMessages.InvalidPageNumber));
        }

        if (request.PageSize is < JourneyListRequest.MIN_PAGE_SIZE or > JourneyListRequest.MAX_PAGE_SIZE) {
            errors.Add(nameof(request.PageSize), nameof(ApiMessages.InvalidPageSize));
        }

        if (request.CountryId is <= 0) {
            errors.Add(nameof(request.CountryId), nameof(ApiMessages.InvalidInputValue));
        }

        if (request.CurrencyId is <= 0) {
            errors.Add(nameof(request.CurrencyId), nameof(ApiMessages.InvalidInputValue));
        }

        if (request.AmountFrom is decimal amountFrom && !JourneyValidationRules.IsValidAmount(amountFrom)) {
            errors.Add(nameof(request.AmountFrom), nameof(ApiMessages.InvalidAmount));
        }

        if (request.AmountTo is decimal amountTo && !JourneyValidationRules.IsValidAmount(amountTo)) {
            errors.Add(nameof(request.AmountTo), nameof(ApiMessages.InvalidAmount));
        }

        if (request.AmountFrom > request.AmountTo) {
            errors.TryAdd(nameof(request.AmountTo), INVALID_FILTER_RANGE);
        }

        if (request.StartDateFrom > request.StartDateTo) {
            errors.Add(nameof(request.StartDateTo), INVALID_FILTER_RANGE);
        }

        if (request.EndDateFrom > request.EndDateTo) {
            errors.Add(nameof(request.EndDateTo), INVALID_FILTER_RANGE);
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
