using AutoMapper;

namespace HotelBookingAPI.Modules.Booking.Models.Mappers;

public class BookingMappingProfile : Profile
{
    public BookingMappingProfile()
    {
        CreateMap<BookingEntity, BookingListDto>()
            .ForMember(d => d.UserName,
                o => o.MapFrom(s => s.User != null ? s.User.FullName : string.Empty))
            .ForMember(d => d.RoomNumber,
                o => o.MapFrom(s => s.Room != null ? s.Room.RoomNumber : string.Empty))
            .ForMember(d => d.RoomType,
                o => o.MapFrom(s => s.Room != null ? s.Room.RoomType : string.Empty))
            .ForMember(d => d.HotelName,
                o => o.MapFrom(s => s.Room != null && s.Room.Hotel != null ? s.Room.Hotel.Name : string.Empty))
            .ForMember(d => d.HotelCity,
                o => o.MapFrom(s => s.Room != null && s.Room.Hotel != null ? s.Room.Hotel.City : string.Empty))
            .ForMember(d => d.NumberOfNights,
                o => o.MapFrom(s => (s.CheckOutDate - s.CheckInDate).Days));
    }
}
