using AutoMapper;
using PersonalTravelPlan.Business.Abstractions;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Data.Abstractions;

namespace PersonalTravelPlan.Business.Services;

public sealed class ReferenceDataService : IReferenceDataService {
    private readonly IReferenceDataRepository m_referenceDataRepository;
    private readonly IMapper m_mapper;

    public ReferenceDataService(
        IReferenceDataRepository referenceDataRepository,
        IMapper mapper) {
        m_referenceDataRepository = referenceDataRepository;
        m_mapper = mapper;
    }

    public async Task<IReadOnlyList<CountryDto>> GetCountriesAsync(
        CancellationToken cancellationToken) {
        var countries = await m_referenceDataRepository.GetCountriesAsync(cancellationToken);

        return m_mapper.Map<CountryDto[]>(countries);
    }

    public async Task<IReadOnlyList<CurrencyDto>> GetCurrenciesAsync(
        CancellationToken cancellationToken) {
        var currencies = await m_referenceDataRepository.GetCurrenciesAsync(cancellationToken);

        return m_mapper.Map<CurrencyDto[]>(currencies);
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

        return m_mapper.Map<PlaceDto[]>(places);
    }
}
