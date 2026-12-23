using AutoMapper;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Queries;

namespace PersonalTravelPlan.Business.Mappings;

public sealed class JourneyMappingProfile : Profile {
    public JourneyMappingProfile() {
        CreateMap<JourneyListRow, JourneyListItemDto>()
            .ForMember(dto => dto.Status, options => options.MapFrom(row => row.Status.ToString()));

        CreateMap<Journey, JourneyDetailsDto>()
            .ForMember(dto => dto.Status, options => options.MapFrom(journey => journey.Status.ToString()))
            .ForMember(dto => dto.PlaceIds, options => options.MapFrom(journey => journey.JourneyPlaces
                .OrderBy(place => place.PlaceId)
                .Select(place => place.PlaceId)))
            .ForMember(dto => dto.RowVersion,
                options => options.MapFrom(journey => Convert.ToBase64String(journey.RowVersion)));
    }
}
