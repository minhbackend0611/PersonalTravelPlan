using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Data.Abstractions;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Business.Validation;

public sealed class JourneyWriteValidator {
    private readonly IReferenceDataRepository m_referenceDataRepository;

    public JourneyWriteValidator(IReferenceDataRepository referenceDataRepository) {
        m_referenceDataRepository = referenceDataRepository;
    }

    internal async Task<(int CountryId, DateOnly StartDate, JourneyStatus Status,
        int? Days, int? Nights, HashSet<int> PlaceIds)> ValidateAsync(
        JourneyWriteRequest request,
        CancellationToken cancellationToken) {
        var errors = new Dictionary<string, string>();

        if (request.CountryId is not int countryId || request.StartDate is not DateOnly startDate) {
            if (!request.CountryId.HasValue) {
                errors.Add(nameof(request.CountryId), nameof(ApiMessages.MissingRequiredFields));
            }

            if (!request.StartDate.HasValue) {
                errors.Add(nameof(request.StartDate), nameof(ApiMessages.MissingRequiredFields));
            }

            throw new JourneyValidationException(errors);
        }

        if (!JourneyValidationRules.TryResolveEnum(request.Status, out JourneyStatus status)) {
            errors.Add(nameof(request.Status), nameof(ApiMessages.InvalidJourneyStatus));
        }

        var (days, nights) = ResolveDuration(
            startDate,
            request.EndDate,
            request.DurationDays,
            request.DurationNights,
            errors);

        if (request.Amount is decimal amount && !JourneyValidationRules.IsValidAmount(amount)) {
            errors.Add(nameof(request.Amount), nameof(ApiMessages.InvalidAmount));
        }

        if (errors.Count > 0) {
            throw new JourneyValidationException(errors);
        }

        var newPlaceIds = request.PlaceIds.ToHashSet();
        await ValidateReferencesAsync(
            countryId,
            request.CurrencyId,
            newPlaceIds.ToArray(),
            errors,
            cancellationToken);

        if (errors.Count > 0) {
            throw new JourneyValidationException(errors);
        }

        return (countryId, startDate, status, days, nights, newPlaceIds);
    }

    private async Task ValidateReferencesAsync(
        int countryId,
        int? currencyId,
        int[] placeIds,
        Dictionary<string, string> errors,
        CancellationToken cancellationToken) {
        bool countryExists = await m_referenceDataRepository
            .CountryExistsAsync(countryId, cancellationToken);

        if (!countryExists) {
            errors.Add(nameof(JourneyWriteRequest.CountryId), nameof(ApiMessages.CountryNotFound));
        }

        if (currencyId.HasValue) {
            bool currencyExists = await m_referenceDataRepository
                .CurrencyExistsAsync(
                    currencyId.Value,
                    cancellationToken);

            if (!currencyExists) {
                errors.Add(nameof(JourneyWriteRequest.CurrencyId), nameof(ApiMessages.CurrencyNotFound));
            }
        }

        if (countryExists && placeIds.Length > 0) {
            int count = await m_referenceDataRepository
                .CountPlacesInCountryAsync(
                    countryId,
                    placeIds,
                    cancellationToken);

            if (count != placeIds.Length) {
                errors.Add(nameof(JourneyWriteRequest.PlaceIds), nameof(ApiMessages.InvalidJourneyPlaces));
            }
        }
    }

    private static (int? Days, int? Nights) ResolveDuration(
        DateOnly startDate,
        DateOnly? endDate,
        int? days,
        int? nights,
        Dictionary<string, string> errors) {
        int? dateDifference = endDate?.DayNumber - startDate.DayNumber;

        if (dateDifference <= 0) {
            errors.Add(nameof(JourneyWriteRequest.EndDate), nameof(ApiMessages.InvalidDateRange));
            dateDifference = null;
        }

        if (days == null && nights == null) {
            return dateDifference.HasValue
                ? (dateDifference.Value + 1, dateDifference.Value)
                : (null, null);
        }

        int? maximumDuration = dateDifference + 1;

        ValidateDurationValue(days, maximumDuration, nameof(JourneyWriteRequest.DurationDays),
            nameof(ApiMessages.DurationDayOutsideDateRange), errors);
        ValidateDurationValue(nights, maximumDuration, nameof(JourneyWriteRequest.DurationNights),
            nameof(ApiMessages.DurationNightOutsideDateRange), errors);

        if (days is > 0 && nights is > 0
            && Math.Abs((long)days.Value - nights.Value) > JourneyLimits.MAX_DAY_NIGHT_DIFFERENCE) {
            errors.TryAdd(nameof(JourneyWriteRequest.DurationDays), nameof(ApiMessages.InvalidDayNightDifference));
            errors.TryAdd(nameof(JourneyWriteRequest.DurationNights), nameof(ApiMessages.InvalidDayNightDifference));
        }

        return (days, nights);
    }

    private static void ValidateDurationValue(
        int? value,
        int? maximumDuration,
        string field,
        string dateRangeError,
        Dictionary<string, string> errors) {
        if (value is null) {
            errors.Add(field, nameof(ApiMessages.IncompleteDuration));
        } else if (value <= 0) {
            errors.Add(field, nameof(ApiMessages.DurationMustBePositive));
        } else if (value > maximumDuration) {
            errors.Add(field, dateRangeError);
        }
    }
}
