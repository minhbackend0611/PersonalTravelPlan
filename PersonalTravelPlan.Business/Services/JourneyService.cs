using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PersonalTravelPlan.Business.Abstractions;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Validation;
using PersonalTravelPlan.Data.Abstractions;
using PersonalTravelPlan.Data.Entities;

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

    public async Task<JourneyListDto> GetJourneysAsync(
        JourneyListRequest request,
        CancellationToken cancellationToken) {
        var criteria = JourneyListQueryValidator.ValidateAndBuildCriteria(request);
        var (items, totalCount) = await m_journeyRepository
            .GetPageAsync(criteria, cancellationToken);

        return new JourneyListDto {
            Items = m_mapper.Map<JourneyListItemDto[]>(items),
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

        return m_mapper.Map<JourneyDetailsDto>(journey);
    }

    public async Task<JourneyDetailsDto> CreateJourneyAsync(
        CreateJourneyRequest request,
        CancellationToken cancellationToken) {
        JourneyWriteValidator.ValidateRequest(request);
        var journey = new Journey();
        await ApplyJourneyDetailsAsync(journey, request, cancellationToken);
        journey.CreatedAtUtc = DateTime.UtcNow;
        m_journeyRepository.Add(journey);

        await m_unitOfWork.SaveChangesAsync(cancellationToken);

        return m_mapper.Map<JourneyDetailsDto>(journey);
    }

    public async Task<JourneyDetailsDto> UpdateJourneyAsync(
        int id,
        UpdateJourneyRequest request,
        CancellationToken cancellationToken) {
        JourneyWriteValidator.ValidateRequest(request);
        var journey = await m_journeyRepository
            .GetByIdForUpdateAsync(id, cancellationToken);

        if (journey == null) {
            throw new JourneyNotFoundException(id);
        }

        if (!journey.RowVersion.AsSpan().SequenceEqual(request.Version)) {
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

        return m_mapper.Map<JourneyDetailsDto>(journey);
    }

    private async Task ApplyJourneyDetailsAsync(
        Journey journey,
        JourneyWriteRequest request,
        CancellationToken cancellationToken) {
        var validated = await m_writeValidator.ValidateAsync(request, cancellationToken);
        var newPlaceIds = validated.PlaceIds;

        journey.Name = request.Name.Trim();
        journey.Description = request.Description.Trim();
        journey.CountryId = validated.CountryId;
        journey.StartDate = validated.StartDate;
        journey.EndDate = request.EndDate;
        journey.CurrencyId = request.CurrencyId;
        journey.Amount = request.Amount;
        journey.DurationDays = validated.Days;
        journey.DurationNights = validated.Nights;
        journey.Status = validated.Status;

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
