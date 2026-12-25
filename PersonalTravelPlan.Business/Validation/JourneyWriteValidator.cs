using System.Text.Json;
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

    internal async Task<ValidatedJourneyDetails> ValidateAsync(
        JourneyWriteRequest request,
        CancellationToken cancellationToken) {
        var errors = new Dictionary<string, FieldValidationError>();

        // MVC validates required request fields before the service runs.
        int countryId = request.CountryId!.Value;
        DateOnly startDate = request.StartDate!.Value;

        if (!JourneyValidationRules.TryResolveEnum(request.Status, out JourneyStatus status)) {
            errors.Add(nameof(request.Status), JourneyValidationRules.InvalidStatus());
        }

        var (days, nights) = ResolveDuration(
            startDate,
            request.EndDate,
            request.DurationDays,
            request.DurationNights,
            errors);

        if (request.Amount is decimal amount && !JourneyValidationRules.IsValidAmount(amount)) {
            errors.Add(nameof(request.Amount), JourneyValidationRules.InvalidAmount());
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

        return new ValidatedJourneyDetails(
            Name: request.Name.Trim(),
            Description: request.Description.Trim(),
            CountryId: countryId,
            StartDate: startDate,
            EndDate: request.EndDate,
            CurrencyId: request.CurrencyId,
            Amount: request.Amount,
            DurationDays: days,
            DurationNights: nights,
            Status: status,
            PlaceIds: newPlaceIds);
    }

    private async Task ValidateReferencesAsync(
        int countryId,
        int? currencyId,
        int[] placeIds,
        Dictionary<string, FieldValidationError> errors,
        CancellationToken cancellationToken) {
        bool countryExists = await m_referenceDataRepository
            .CountryExistsAsync(countryId, cancellationToken);

        if (!countryExists) {
            errors.Add(nameof(JourneyWriteRequest.CountryId), new(
                FieldErrorCodes.REFERENCE_NOT_FOUND, nameof(ApiMessages.CountryNotFound)));
        }

        if (currencyId.HasValue) {
            bool currencyExists = await m_referenceDataRepository
                .CurrencyExistsAsync(
                    currencyId.Value,
                    cancellationToken);

            if (!currencyExists) {
                errors.Add(nameof(JourneyWriteRequest.CurrencyId), new(
                    FieldErrorCodes.REFERENCE_NOT_FOUND, nameof(ApiMessages.CurrencyNotFound)));
            }
        }

        if (countryExists && placeIds.Length > 0) {
            int count = await m_referenceDataRepository
                .CountPlacesInCountryAsync(
                    countryId,
                    placeIds,
                    cancellationToken);

            if (count != placeIds.Length) {
                errors.Add(nameof(JourneyWriteRequest.PlaceIds), new(
                    FieldErrorCodes.INVALID_PLACES_FOR_COUNTRY, nameof(ApiMessages.InvalidJourneyPlaces)));
            }
        }
    }

    private static (int? Days, int? Nights) ResolveDuration(
        DateOnly startDate,
        DateOnly? endDate,
        int? days,
        int? nights,
        Dictionary<string, FieldValidationError> errors) {
        int? dateDifference = endDate?.DayNumber - startDate.DayNumber;

        if (dateDifference <= 0) {
            errors.Add(nameof(JourneyWriteRequest.EndDate), new(
                FieldErrorCodes.INVALID_DATE_ORDER,
                nameof(ApiMessages.InvalidDateRange),
                new Dictionary<string, object> {
                    ["otherField"] = JsonNamingPolicy.CamelCase.ConvertName(nameof(JourneyWriteRequest.StartDate))
                }));
            dateDifference = null;
        }

        if (days == null && nights == null) {
            return dateDifference.HasValue
                ? (dateDifference.Value + 1, dateDifference.Value)
                : (null, null);
        }

        int? maximumDuration = dateDifference + 1;

        AddDurationError(days, nameof(JourneyWriteRequest.DurationDays), nameof(ApiMessages.DurationDayOutsideDateRange));
        AddDurationError(nights, nameof(JourneyWriteRequest.DurationNights), nameof(ApiMessages.DurationNightOutsideDateRange));

        if (days is > 0 && nights is > 0
            && Math.Abs((long)days.Value - nights.Value) > JourneyLimits.MAX_DAY_NIGHT_DIFFERENCE) {
            var error = new FieldValidationError(
                FieldErrorCodes.DURATION_DIFFERENCE_EXCEEDED,
                nameof(ApiMessages.InvalidDayNightDifference),
                new Dictionary<string, object> { ["maxDifference"] = JourneyLimits.MAX_DAY_NIGHT_DIFFERENCE });
            errors.TryAdd(nameof(JourneyWriteRequest.DurationDays), error);
            errors.TryAdd(nameof(JourneyWriteRequest.DurationNights), error);
        }

        return (days, nights);

        void AddDurationError(int? value, string field, string dateRangeError) {
            if (value is null) {
                errors.Add(field, new(FieldErrorCodes.DURATION_INCOMPLETE, nameof(ApiMessages.IncompleteDuration)));
            } else if (value <= 0) {
                errors.Add(field, new(
                    FieldErrorCodes.DURATION_NOT_POSITIVE,
                    nameof(ApiMessages.DurationMustBePositive),
                    new Dictionary<string, object> { ["exclusiveMin"] = 0 }));
            } else if (maximumDuration is int max && value > max) {
                errors.Add(field, new(
                    FieldErrorCodes.DURATION_EXCEEDS_DATE_RANGE,
                    dateRangeError,
                    new Dictionary<string, object> { ["max"] = max }));
            }
        }
    }
}
