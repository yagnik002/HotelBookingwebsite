namespace HotelBookingAPI.Modules.Booking.Services;

public interface IBookingService
{
    Task<BookingListDto?> CreateAsync(int userId, BookingCreateDto dto);
    Task<List<BookingListDto>> GetUserBookingsAsync(int userId);
    Task<List<BookingListDto>> GetAllAsync();
    Task<BookingListDto?> GetByIdAsync(int id);
    Task<bool> CancelAsync(int bookingId, int userId, bool isAdmin);
    Task<bool> UpdateStatusAsync(int id, string status);
    Task<bool> UpdatePaymentStatusAsync(int id, string paymentStatus);
}
