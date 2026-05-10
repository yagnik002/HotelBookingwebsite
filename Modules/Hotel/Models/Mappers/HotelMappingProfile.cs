using AutoMapper;

namespace HotelBookingAPI.Modules.Hotel.Models.Mappers;

public class HotelMappingProfile : Profile
{
    public HotelMappingProfile()
    {
        CreateMap<HotelCreateDto, HotelEntity>();
        CreateMap<HotelEditDto, HotelEntity>();

        CreateMap<HotelEntity, HotelListDto>()
            .ForMember(d => d.TotalRooms,
                o => o.MapFrom(s => s.Rooms == null ? 0 : s.Rooms.Count))
            .ForMember(d => d.TotalReviews,
                o => o.MapFrom(s => s.Reviews == null ? 0 : s.Reviews.Count))
            .ForMember(d => d.AverageRating,
                o => o.MapFrom(s => s.Reviews != null && s.Reviews.Count > 0
                    ? s.Reviews.Average(r => r.Rating)
                    : 0));
    }
}
