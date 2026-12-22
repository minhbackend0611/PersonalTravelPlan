using Microsoft.EntityFrameworkCore;
using PersonalTravelPlan.Business.Abstractions;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Data.Abstractions;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;
using PersonalTravelPlan.Data.Queries;

namespace PersonalTravelPlan.Business.Services;

public sealed class JourneyService : IJourneyService {
    private const decimal MAX_AMOUNT = 9999999999999999.99m;
    private const int MAX_PAGE_SIZE = 100;
    private const string INVALID_DURATION = "InvalidDuration";
    private const string INVALID_FILTER_RANGE = "InvalidFilterRange";

    private readonly IJourneyRepository m_journeyRepository;
    private readonly IReferenceDataRepository m_referenceDataRepository;
    private readonly IUnitOfWork m_unitOfWork;

    public JourneyService(
        IJourneyRepository journeyRepository,
        IReferenceDataRepository referenceDataRepository,
        IUnitOfWork unitOfWork) {
        m_journeyRepository = journeyRepository;
        m_referenceDataRepository = referenceDataRepository;
        m_unitOfWork = unitOfWork;
    }

    public Task<int> GetJourneyCountAsync(
        CancellationToken cancellationToken) {
        return m_journeyRepository.CountAsync(cancellationToken);
    }

    public async Task<JourneyListDto> GetJourneysAsync(
        JourneyListRequest request,
        CancellationToken cancellationToken) {
        var criteria = BuildListCriteria(request);
        var (items, totalCount) = await m_journeyRepository
            .GetPageAsync(criteria, cancellationToken);

        return new JourneyListDto {
            Items = items.Select(MapToListItemDto).ToArray(),
            Page = criteria.Page,
            PageSize = criteria.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling((double)totalCount / criteria.PageSize)
        };
    }

    public async Task<JourneyDetailsDto> GetJourneyByIdAsync(
        int id,
        CancellationToken cancellationToken) {
        var journey = await m_journeyRepository
            .GetByIdForReadAsync(id, cancellationToken);

        if (journey == null) {
            throw new JourneyNotFoundException(id);
        }

        return MapToDetailsDto(journey);
    }

    public async Task<JourneyDetailsDto> CreateJourneyAsync(
        CreateJourneyRequest request,
        CancellationToken cancellationToken) {
        var journey = new Journey();
        await ApplyJourneyDetailsAsync(journey, request, cancellationToken);
        journey.CreatedAtUtc = DateTime.UtcNow;
        m_journeyRepository.Add(journey);

        await m_unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDetailsDto(journey);
    }

    public async Task<JourneyDetailsDto> UpdateJourneyAsync(
        int id,
        UpdateJourneyRequest request,
        IReadOnlyCollection<string> expectedVersions,
        CancellationToken cancellationToken) {
        var journey = await m_journeyRepository
            .GetByIdForUpdateAsync(id, cancellationToken);

        if (journey == null) {
            throw new JourneyNotFoundException(id);
        }

        string currentVersion = Convert.ToBase64String(journey.RowVersion);
        if (!expectedVersions.Contains(currentVersion, StringComparer.Ordinal)) {
            throw new JourneyVersionMismatchException(id);
        }

        await ApplyJourneyDetailsAsync(journey, request, cancellationToken);
        journey.UpdatedAtUtc = DateTime.UtcNow;

        // Ensure SQL Server checks RowVersion even when only the join rows change.
        m_journeyRepository.MarkUpdatedAtModified(journey);

        try {
            await m_unitOfWork.SaveChangesAsync(cancellationToken);
        } catch (DbUpdateConcurrencyException exception) {
            throw new JourneyVersionMismatchException(id, exception);
        }

        return MapToDetailsDto(journey);
    }

    private static JourneyListCriteria BuildListCriteria(JourneyListRequest request) {
        var errors = new Dictionary<string, string>();
        JourneyStatus? status = null;
        if (request.Status is string statusText) {
            if (TryResolveEnum(statusText, out JourneyStatus parsedStatus)) {
                status = parsedStatus;
            } else {
                errors.Add(nameof(request.Status), "InvalidJourneyStatus");
            }
        }

        if (!TryResolveEnum(request.SortBy, out JourneySortField sortBy)) {
            errors.Add(nameof(request.SortBy), "InvalidJourneySortField");
        }

        bool sortDescending = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        if (!sortDescending && !string.Equals(request.SortDirection, "asc", StringComparison.OrdinalIgnoreCase)) {
            errors.Add(nameof(request.SortDirection), "InvalidSortDirection");
        }

        if (request.Page < 1) {
            errors.Add(nameof(request.Page), "InvalidPageNumber");
        }

        if (request.PageSize is < 1 or > MAX_PAGE_SIZE) {
            errors.Add(nameof(request.PageSize), "InvalidPageSize");
        }

        if (request.CountryId is <= 0) {
            errors.Add(nameof(request.CountryId), "InvalidInputValue");
        }

        if (request.CurrencyId is <= 0) {
            errors.Add(nameof(request.CurrencyId), "InvalidInputValue");
        }

        if (request.AmountFrom is decimal amountFrom && !IsValidAmount(amountFrom)) {
            errors.Add(nameof(request.AmountFrom), "InvalidAmount");
        }

        if (request.AmountTo is decimal amountTo && !IsValidAmount(amountTo)) {
            errors.Add(nameof(request.AmountTo), "InvalidAmount");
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

    private async Task ApplyJourneyDetailsAsync(
        Journey journey,
        JourneyWriteRequest request,
        CancellationToken cancellationToken) {
        var errors = new Dictionary<string, string>();

        if (request.CountryId is not int countryId || request.StartDate is not DateOnly startDate) {
            if (!request.CountryId.HasValue) {
                errors.Add(nameof(request.CountryId), "MissingRequiredFields");
            }

            if (!request.StartDate.HasValue) {
                errors.Add(nameof(request.StartDate), "MissingRequiredFields");
            }

            throw new JourneyValidationException(errors);
        }

        if (!TryResolveEnum(request.Status, out JourneyStatus status)) {
            errors.Add(nameof(request.Status), "InvalidJourneyStatus");
        }

        var (days, nights) = ResolveDuration(
            startDate,
            request.EndDate,
            request.DurationDays,
            request.DurationNights,
            errors);

        if (request.Amount is decimal amount && !IsValidAmount(amount)) {
            errors.Add(nameof(request.Amount), "InvalidAmount");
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

        journey.Name = request.Name.Trim();
        journey.Description = request.Description.Trim();
        journey.CountryId = countryId;
        journey.StartDate = startDate;
        journey.EndDate = request.EndDate;
        journey.CurrencyId = request.CurrencyId;
        journey.Amount = request.Amount;
        journey.DurationDays = days;
        journey.DurationNights = nights;
        journey.Status = status;

        foreach (var journeyPlace in journey.JourneyPlaces.ToArray()) {
            if (!newPlaceIds.Remove(journeyPlace.PlaceId)) {
                journey.JourneyPlaces.Remove(journeyPlace);
            }
        }

        foreach (int placeId in newPlaceIds) {
            journey.JourneyPlaces.Add(new JourneyPlace {
                PlaceId = placeId
            });
        }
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
            errors.Add(nameof(JourneyWriteRequest.CountryId), "CountryNotFound");
        }

        if (currencyId.HasValue) {
            bool currencyExists = await m_referenceDataRepository
                .CurrencyExistsAsync(
                    currencyId.Value,
                    cancellationToken);

            if (!currencyExists) {
                errors.Add(nameof(JourneyWriteRequest.CurrencyId), "CurrencyNotFound");
            }
        }

        if (countryExists && placeIds.Length > 0) {
            int count = await m_referenceDataRepository
                .CountPlacesInCountryAsync(
                    countryId,
                    placeIds,
                    cancellationToken);

            if (count != placeIds.Length) {
                errors.Add(nameof(JourneyWriteRequest.PlaceIds), "InvalidJourneyPlaces");
            }
        }
    }

    private static bool TryResolveEnum<TEnum>(string? value, out TEnum result) where TEnum : struct, Enum {
        return Enum.TryParse(value, ignoreCase: true, out result)
            && Enum.IsDefined(result)
            && string.Equals(
                result.ToString(),
                value,
                StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsValidAmount(decimal amount) {
        return Math.Abs(amount) <= MAX_AMOUNT && decimal.Round(amount, 2) == amount;
    }

    private static (int? Days, int? Nights) ResolveDuration(
        DateOnly startDate,
        DateOnly? endDate,
        int? days,
        int? nights,
        Dictionary<string, string> errors) {
        int? dateDifference = endDate?.DayNumber - startDate.DayNumber;

        if (dateDifference <= 0) {
            errors.Add(nameof(JourneyWriteRequest.EndDate), "InvalidDateRange");
            dateDifference = null;
        }

        if (days == null && nights == null) {
            return dateDifference.HasValue
                ? (dateDifference.Value + 1, dateDifference.Value)
                : (null, null);
        }

        int? maximumDuration = dateDifference + 1;

        if (days is null or <= 0 || days > maximumDuration) {
            errors.Add(nameof(JourneyWriteRequest.DurationDays), INVALID_DURATION);
        }

        if (nights is null or <= 0 || nights > maximumDuration) {
            errors.Add(nameof(JourneyWriteRequest.DurationNights), INVALID_DURATION);
        }

        if (days is > 0 && nights is > 0 && Math.Abs((long)days.Value - nights.Value) > 1) {
            errors.TryAdd(nameof(JourneyWriteRequest.DurationDays), INVALID_DURATION);
            errors.TryAdd(nameof(JourneyWriteRequest.DurationNights), INVALID_DURATION);
        }

        return (days, nights);
    }

    private static JourneyListItemDto MapToListItemDto(JourneyListRow row) {
        return new JourneyListItemDto {
            Id = row.Id,
            Name = row.Name,
            Description = row.Description,
            CountryId = row.CountryId,
            CountryName = row.CountryName,
            CountryCode = row.CountryCode,
            StartDate = row.StartDate,
            EndDate = row.EndDate,
            CurrencyId = row.CurrencyId,
            CurrencyCode = row.CurrencyCode,
            Amount = row.Amount,
            Status = row.Status.ToString()
        };
    }

    private static JourneyDetailsDto MapToDetailsDto(Journey journey) {
        return new JourneyDetailsDto {
            Id = journey.Id,
            Name = journey.Name,
            Description = journey.Description,
            CountryId = journey.CountryId,
            StartDate = journey.StartDate,
            EndDate = journey.EndDate,
            CurrencyId = journey.CurrencyId,
            Amount = journey.Amount,
            DurationDays = journey.DurationDays,
            DurationNights = journey.DurationNights,
            Status = journey.Status.ToString(),
            PlaceIds = journey.JourneyPlaces
                .OrderBy(journeyPlace => journeyPlace.PlaceId)
                .Select(journeyPlace => journeyPlace.PlaceId)
                .ToArray(),
            RowVersion = Convert.ToBase64String(journey.RowVersion)
        };
    }
}
