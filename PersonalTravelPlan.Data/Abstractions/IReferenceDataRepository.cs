using PersonalTravelPlan.Data.Entities;

namespace PersonalTravelPlan.Data.Abstractions;

public interface IReferenceDataRepository {
    Task<List<Country>> GetCountriesAsync(
        CancellationToken cancellationToken);

    Task<List<Currency>> GetCurrenciesAsync(
        CancellationToken cancellationToken);

    Task<List<Place>> GetPlacesByCountryAsync(
        int countryId,
        CancellationToken cancellationToken);

    Task<bool> CountryExistsAsync(
        int countryId,
        CancellationToken cancellationToken);

    Task<bool> CurrencyExistsAsync(
        int currencyId,
        CancellationToken cancellationToken);

    Task<int> CountPlacesInCountryAsync(
        int countryId,
        int[] placeIds,
        CancellationToken cancellationToken);
}