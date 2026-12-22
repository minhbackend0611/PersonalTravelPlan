using PersonalTravelPlan.Business.Abstractions;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Data.Abstractions;

namespace PersonalTravelPlan.Business.Services;

public sealed class ReferenceDataService : IReferenceDataService {
    private readonly IReferenceDataRepository m_referenceDataRepository;

    public ReferenceDataService(IReferenceDataRepository referenceDataRepository) {
        m_referenceDataRepository = referenceDataRepository;
    }

    public async Task<IReadOnlyList<CountryDto>> GetCountriesAsync(
        CancellationToken cancellationToken) {
        var countries = await m_referenceDataRepository.GetCountriesAsync(cancellationToken);

        return countries
            .Select(country => new CountryDto(country.Id, country.Code, country.Name))
            .ToArray();
    }

    public async Task<IReadOnlyList<CurrencyDto>> GetCurrenciesAsync(
        CancellationToken cancellationToken) {
        var currencies = await m_referenceDataRepository.GetCurrenciesAsync(cancellationToken);

        return currencies
            .Select(currency => new CurrencyDto(currency.Id, currency.Code, currency.Name))
            .ToArray();
    }

    public async Task<IReadOnlyList<PlaceDto>> GetPlacesByCountryAsync(
        int countryId,
        CancellationToken cancellationToken) {
        bool countryExists = await m_referenceDataRepository.CountryExistsAsync(
            countryId,
            cancellationToken);

        if (!countryExists) {
            throw new CountryNotFoundException(countryId);
        }

        var places = await m_referenceDataRepository.GetPlacesByCountryAsync(
            countryId,
            cancellationToken);

        return places
            .Select(place => new PlaceDto(place.Id, place.Name))
            .ToArray();
    }
}
