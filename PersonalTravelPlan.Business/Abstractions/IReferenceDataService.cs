using PersonalTravelPlan.Business.DTOs;

namespace PersonalTravelPlan.Business.Abstractions;

public interface IReferenceDataService {
    Task<IReadOnlyList<CountryDto>> GetCountriesAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<CurrencyDto>> GetCurrenciesAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<PlaceDto>> GetPlacesByCountryAsync(
        int countryId,
        CancellationToken cancellationToken);
}
