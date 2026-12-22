using Microsoft.EntityFrameworkCore;
using PersonalTravelPlan.Data.Abstractions;
using PersonalTravelPlan.Data.Entities;

namespace PersonalTravelPlan.Data.Repositories;

public sealed class ReferenceDataRepository : IReferenceDataRepository {
    private readonly AppDbContext m_context;

    public ReferenceDataRepository(AppDbContext context) {
        m_context = context;
    }

    public Task<List<Country>> GetCountriesAsync(
        CancellationToken cancellationToken) {
        return m_context.Countries
            .AsNoTracking()
            .OrderBy(country => country.Name)
            .ThenBy(country => country.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Currency>> GetCurrenciesAsync(
        CancellationToken cancellationToken) {
        return m_context.Currencies
            .AsNoTracking()
            .OrderBy(currency => currency.Name)
            .ThenBy(currency => currency.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Place>> GetPlacesByCountryAsync(
        int countryId,
        CancellationToken cancellationToken) {
        return m_context.Places
            .AsNoTracking()
            .Where(place => place.CountryId == countryId)
            .OrderBy(place => place.Name)
            .ThenBy(place => place.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> CountryExistsAsync(
        int countryId,
        CancellationToken cancellationToken) {
        return m_context.Countries.AnyAsync(
            country => country.Id == countryId,
            cancellationToken);
    }

    public Task<bool> CurrencyExistsAsync(
        int currencyId,
        CancellationToken cancellationToken) {
        return m_context.Currencies.AnyAsync(
            currency => currency.Id == currencyId,
            cancellationToken);
    }

    public Task<int> CountPlacesInCountryAsync(
        int countryId,
        int[] placeIds,
        CancellationToken cancellationToken) {
        return m_context.Places
            .Where(place => place.CountryId == countryId
                && placeIds.Contains(place.Id))
            .CountAsync(cancellationToken);
    }
}