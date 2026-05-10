namespace HotelBookingAPI.Modules.Room.Services;

public interface IRoomService
{
    Task<List<RoomListDto>> GetByHotelAsync(int hotelId, DateTime? checkIn, DateTime? checkOut);
    Task<RoomListDto?> GetByIdAsync(int id);
    Task<RoomListDto> CreateAsync(RoomCreateDto dto);
    Task<RoomListDto?> UpdateAsync(int id, RoomEditDto dto);
    Task<bool> DeleteAsync(int id);
}
