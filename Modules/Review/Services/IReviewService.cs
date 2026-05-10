namespace HotelBookingAPI.Modules.Review.Services;

public interface IReviewService
{
    Task<List<ReviewListDto>> GetByHotelAsync(int hotelId);
    Task<ReviewListDto?> CreateAsync(int userId, ReviewCreateDto dto);
    Task<bool> DeleteAsync(int id, int userId, bool isAdmin);
}
