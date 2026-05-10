namespace HotelBookingAPI.Modules.Hotel.Services;

public interface IHotelService
{
    Task<List<HotelListDto>> GetAllAsync(HotelFilterDto filter);
    Task<HotelListDto?> GetByIdAsync(int id);
    Task<HotelListDto> CreateAsync(HotelCreateDto dto);
    Task<HotelListDto?> UpdateAsync(int id, HotelEditDto dto);
    Task<bool> DeleteAsync(int id);
}
