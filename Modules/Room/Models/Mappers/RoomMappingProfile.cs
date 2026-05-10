using AutoMapper;

namespace HotelBookingAPI.Modules.Room.Models.Mappers;

public class RoomMappingProfile : Profile
{
    public RoomMappingProfile()
    {
        CreateMap<RoomCreateDto, RoomEntity>();
        CreateMap<RoomEditDto, RoomEntity>();

        CreateMap<RoomEntity, RoomListDto>()
            .ForMember(d => d.HotelName,
                o => o.MapFrom(s => s.Hotel != null ? s.Hotel.Name : string.Empty))
            .ForMember(d => d.Amenities,
                o => o.MapFrom(s =>
                    s.Amenities.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(a => a.Trim())
                        .ToList()));
    }
}
