using AutoMapper;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Data.Entities;

namespace PersonalTravelPlan.Business.Mappings;

public sealed class ReferenceDataMappingProfile : Profile {
    public ReferenceDataMappingProfile() {
        CreateMap<Country, CountryDto>();
        CreateMap<Currency, CurrencyDto>();
        CreateMap<Place, PlaceDto>();
    }
}
