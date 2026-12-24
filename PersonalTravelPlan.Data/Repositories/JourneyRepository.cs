using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PersonalTravelPlan.Data.Abstractions;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;
using PersonalTravelPlan.Data.Queries;

namespace PersonalTravelPlan.Data.Repositories;

public sealed class JourneyRepository : IJourneyRepository {
    private readonly AppDbContext m_context;

    public JourneyRepository(AppDbContext context) {
        m_context = context;
    }

    public Task<int> CountAsync(
        CancellationToken cancellationToken) {
        return m_context.Journeys.CountAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<JourneyListRow> Items, int TotalCount)> GetPageAsync(
        JourneyListCriteria criteria,
        CancellationToken cancellationToken) {
        var filtered = ApplyFilters(m_context.Journeys.AsNoTracking(), criteria);
        int totalCount = await filtered.CountAsync(cancellationToken);

        long offset = (criteria.Page - 1L) * criteria.PageSize;
        if (offset >= totalCount) {
            return (Array.Empty<JourneyListRow>(), totalCount);
        }

        var items = await ApplySorting(filtered, criteria.SortBy, criteria.SortDescending)
            .ThenBy(journey => journey.Id)
            .Skip((int)offset)
            .Take(criteria.PageSize)
            .Select(journey => new JourneyListRow {
                Id = journey.Id,
                Name = journey.Name,
                Description = journey.Description,
                CountryId = journey.CountryId,
                CountryName = journey.Country.Name,
                CountryCode = journey.Country.Code,
                StartDate = journey.StartDate,
                EndDate = journey.EndDate,
                CurrencyId = journey.CurrencyId,
                CurrencyCode = journey.Currency != null ? journey.Currency.Code : null,
                Amount = journey.Amount,
                Status = journey.Status
            })
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<Journey?> GetByIdForReadAsync(
        int id,
        CancellationToken cancellationToken) {
        return m_context.Journeys
            .AsNoTracking()
            .Include(journey => journey.JourneyPlaces)
            .SingleOrDefaultAsync(
                journey => journey.Id == id,
                cancellationToken);
    }

    public Task<Journey?> GetByIdForUpdateAsync(
        int id,
        CancellationToken cancellationToken) {
        return m_context.Journeys
            .AsTracking()
            .Include(journey => journey.JourneyPlaces)
            .SingleOrDefaultAsync(
                journey => journey.Id == id,
                cancellationToken);
    }

    public Task<Journey?> GetByIdForDeleteAsync(
        int id,
        CancellationToken cancellationToken) {
        return m_context.Journeys
            .AsTracking()
            .SingleOrDefaultAsync(journey => journey.Id == id, cancellationToken);
    }

    public Task<List<Journey>> GetByIdsForDeleteAsync(
        int[] ids,
        CancellationToken cancellationToken) {
        return m_context.Journeys
            .AsTracking()
            .Where(journey => EF.Parameter(ids).Contains(journey.Id))
            .ToListAsync(cancellationToken);
    }

    public void Add(Journey journey) {
        m_context.Journeys.Add(journey);
    }

    public void Remove(Journey journey) {
        m_context.Journeys.Remove(journey);
    }

    public void RemoveRange(IEnumerable<Journey> journeys) {
        m_context.Journeys.RemoveRange(journeys);
    }

    private static IQueryable<Journey> ApplyFilters(
        IQueryable<Journey> query,
        JourneyListCriteria criteria) {
        if (criteria.Search is { Length: > 0 } search) {
            query = query.Where(journey => journey.Name.Contains(search)
                || journey.Description.Contains(search));
        }

        if (criteria.CountryId is int countryId) {
            query = query.Where(journey => journey.CountryId == countryId);
        }

        if (criteria.CurrencyId is int currencyId) {
            query = query.Where(journey => journey.CurrencyId == currencyId);
        }

        if (criteria.Status is JourneyStatus status) {
            query = query.Where(journey => journey.Status == status);
        }

        if (criteria.AmountFrom is decimal amountFrom) {
            query = query.Where(journey => journey.Amount >= amountFrom);
        }

        if (criteria.AmountTo is decimal amountTo) {
            query = query.Where(journey => journey.Amount <= amountTo);
        }

        if (criteria.StartDateFrom is DateOnly startDateFrom) {
            query = query.Where(journey => journey.StartDate >= startDateFrom);
        }

        if (criteria.StartDateTo is DateOnly startDateTo) {
            query = query.Where(journey => journey.StartDate <= startDateTo);
        }

        if (criteria.EndDateFrom is DateOnly endDateFrom) {
            query = query.Where(journey => journey.EndDate >= endDateFrom);
        }

        if (criteria.EndDateTo is DateOnly endDateTo) {
            query = query.Where(journey => journey.EndDate <= endDateTo);
        }

        return query;
    }

    private static IOrderedQueryable<Journey> ApplySorting(
        IQueryable<Journey> query,
        JourneySortField sortBy,
        bool descending) {
        IOrderedQueryable<Journey> OrderBy<TKey>(Expression<Func<Journey, TKey>> keySelector) {
            return descending
                ? query.OrderByDescending(keySelector)
                : query.OrderBy(keySelector);
        }

        return sortBy switch {
            JourneySortField.StartDate => OrderBy(journey => journey.StartDate),
            JourneySortField.EndDate => OrderBy(journey => journey.EndDate),
            JourneySortField.Name => OrderBy(journey => journey.Name),
            JourneySortField.Description => OrderBy(journey => journey.Description),
            JourneySortField.Country => OrderBy(journey => journey.Country.Name),
            JourneySortField.Currency => OrderBy(journey => journey.Currency != null ? journey.Currency.Code : null),
            JourneySortField.Amount => OrderBy(journey => journey.Amount),
            JourneySortField.Status => OrderBy(journey => journey.Status),
            _ => throw new ArgumentOutOfRangeException(nameof(sortBy))
        };
    }
}
