using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PersonalTravelPlan.Business.Abstractions;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Validation;
using PersonalTravelPlan.Data.Abstractions;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Business.Services;

public sealed class JourneyService : IJourneyService {
    private readonly IJourneyRepository m_journeyRepository;
    private readonly JourneyWriteValidator m_writeValidator;
    private readonly IUnitOfWork m_unitOfWork;
    private readonly IMapper m_mapper;

    public JourneyService(
        IJourneyRepository journeyRepository,
        JourneyWriteValidator writeValidator,
        IUnitOfWork unitOfWork,
        IMapper mapper) {
        m_journeyRepository = journeyRepository;
        m_writeValidator = writeValidator;
        m_unitOfWork = unitOfWork;
        m_mapper = mapper;
    }

    public Task<int> GetJourneyCountAsync(
        CancellationToken cancellationToken) {
        return m_journeyRepository.CountAsync(cancellationToken);
    }

    public async Task<PagedResult<JourneyListItemDto>> GetJourneysAsync(
        JourneyListRequest request,
        CancellationToken cancellationToken) {
        var criteria = JourneyListQueryValidator.ValidateAndBuildCriteria(request);
        var (items, totalCount) = await m_journeyRepository
            .GetPageAsync(criteria, cancellationToken);

        return new PagedResult<JourneyListItemDto>(
            Items: m_mapper.Map<JourneyListItemDto[]>(items),
            Page: criteria.Page,
            PageSize: criteria.PageSize,
            TotalCount: totalCount,
            TotalPages: (int)Math.Ceiling((double)totalCount / criteria.PageSize));
    }

    public async Task<JourneyDetailsDto> GetJourneyByIdAsync(
        int id,
        CancellationToken cancellationToken) {
        var journey = await m_journeyRepository
            .GetByIdForReadAsync(id, cancellationToken);

        if (journey == null) {
            throw new JourneyNotFoundException(id);
        }

        return m_mapper.Map<JourneyDetailsDto>(journey);
    }

    public async Task<JourneyDetailsDto> CreateJourneyAsync(
        CreateJourneyRequest request,
        CancellationToken cancellationToken) {
        var journey = new Journey();
        var details = await m_writeValidator.ValidateAsync(request, cancellationToken);
        ApplyJourneyDetails(journey, details);
        journey.CreatedAtUtc = DateTime.UtcNow;
        m_journeyRepository.Add(journey);

        await m_unitOfWork.SaveChangesAsync(cancellationToken);

        return m_mapper.Map<JourneyDetailsDto>(journey);
    }

    public async Task<JourneyDetailsDto> UpdateJourneyAsync(
        int id,
        UpdateJourneyRequest request,
        CancellationToken cancellationToken) {
        var journey = await m_journeyRepository
            .GetByIdForUpdateAsync(id, cancellationToken);

        if (journey == null) {
            throw new JourneyNotFoundException(id);
        }

        if (!journey.RowVersion.AsSpan().SequenceEqual(request.Version)) {
            throw new JourneyVersionMismatchException(id);
        }

        var details = await m_writeValidator.ValidateAsync(request, cancellationToken);
        ApplyJourneyDetails(journey, details);
        journey.UpdatedAtUtc = DateTime.UtcNow;

        try {
            await m_unitOfWork.SaveChangesAsync(cancellationToken);
        } catch (DbUpdateConcurrencyException exception) {
            throw new JourneyVersionMismatchException(id, exception);
        }

        return m_mapper.Map<JourneyDetailsDto>(journey);
    }

    public async Task DeleteJourneyAsync(
        int id,
        CancellationToken cancellationToken) {
        var journey = await m_journeyRepository.GetByIdForDeleteAsync(id, cancellationToken)
            ?? throw new JourneyNotFoundException(id);

        EnsureJourneyCanBeDeleted(journey);

        m_journeyRepository.Remove(journey);

        try {
            await m_unitOfWork.SaveChangesAsync(cancellationToken);
        } catch (DbUpdateConcurrencyException exception) {
            throw new JourneyVersionMismatchException(id, exception);
        }
    }

    public async Task BulkDeleteJourneysAsync(
        BulkDeleteJourneysRequest request,
        CancellationToken cancellationToken) {
        var journeyIds = request.JourneyIds;
        if (journeyIds is null || journeyIds.Length == 0 || journeyIds.Any(id => id <= 0)) {
            throw new InvalidBulkDeleteJourneyIdsException();
        }

        int[] distinctIds = journeyIds.Distinct().ToArray();
        var journeys = await m_journeyRepository.GetByIdsForDeleteAsync(distinctIds, cancellationToken);
        if (journeys.Count != distinctIds.Length) {
            var foundIds = journeys.Select(journey => journey.Id).ToHashSet();
            throw new JourneyNotFoundException(distinctIds.First(id => !foundIds.Contains(id)));
        }

        foreach (var journey in journeys) {
            EnsureJourneyCanBeDeleted(journey);
        }

        m_journeyRepository.RemoveRange(journeys);
        try {
            await m_unitOfWork.SaveChangesAsync(cancellationToken);
        } catch (DbUpdateConcurrencyException exception) {
            throw new JourneyVersionMismatchException(exception);
        }
    }

    private static void EnsureJourneyCanBeDeleted(Journey journey) {
        if (journey.Status != JourneyStatus.Planning) {
            throw new JourneyDeletionNotAllowedException(journey.Id, journey.Status);
        }
    }

    private static void ApplyJourneyDetails(Journey journey, ValidatedJourneyDetails details) {
        var newPlaceIds = details.PlaceIds.ToHashSet();

        journey.Name = details.Name;
        journey.Description = details.Description;
        journey.CountryId = details.CountryId;
        journey.StartDate = details.StartDate;
        journey.EndDate = details.EndDate;
        journey.CurrencyId = details.CurrencyId;
        journey.Amount = details.Amount;
        journey.DurationDays = details.DurationDays;
        journey.DurationNights = details.DurationNights;
        journey.Status = details.Status;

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
}
