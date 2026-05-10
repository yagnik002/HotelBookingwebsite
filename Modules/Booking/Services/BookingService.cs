using AutoMapper;

namespace HotelBookingAPI.Modules.Booking.Services;

public class BookingService(
    IBookingRepository repository,
    IMapper mapper,
    BookingCacheManager cache) : IBookingService
{
    public async Task<BookingListDto?> CreateAsync(int userId, BookingCreateDto dto)
    {
        var room = await repository.GetRoomWithBookingsAsync(dto.RoomId);
        if (room == null || !room.IsAvailable) return null;

        var hasConflict = room.Bookings.Any(b =>
            b.Status != "Cancelled" &&
            b.CheckInDate < dto.CheckOutDate &&
            b.CheckOutDate > dto.CheckInDate);
        if (hasConflict) return null;

        var nights = (dto.CheckOutDate - dto.CheckInDate).Days;
        if (nights <= 0) return null;

        var booking = new BookingEntity
        {
            UserId = userId,
            RoomId = dto.RoomId,
            CheckInDate = dto.CheckInDate,
            CheckOutDate = dto.CheckOutDate,
            NumberOfGuests = dto.NumberOfGuests,
            TotalAmount = room.PricePerNight * nights,
            SpecialRequests = dto.SpecialRequests,
            Status = "Confirmed"
        };

        await repository.AddAsync(booking);
        await repository.SaveChangesAsync();
        cache.Invalidate();
        return await GetByIdAsync(booking.Id);
    }

    public async Task<List<BookingListDto>> GetUserBookingsAsync(int userId)
    {
        var bookings = await repository.GetByUserAsync(userId);
        return bookings.Select(mapper.Map<BookingListDto>).ToList();
    }

    public async Task<List<BookingListDto>> GetAllAsync()
    {
        var bookings = await repository.GetAllAsync();
        return bookings.Select(mapper.Map<BookingListDto>).ToList();
    }

    public async Task<BookingListDto?> GetByIdAsync(int id)
    {
        var cached = cache.Get(id);
        if (cached != null) return cached;

        var booking = await repository.GetByIdAsync(id);
        if (booking == null) return null;

        var dto = mapper.Map<BookingListDto>(booking);
        cache.Set(id, dto);
        return dto;
    }

    public async Task<bool> CancelAsync(int bookingId, int userId, bool isAdmin)
    {
        var booking = await repository.FindAsync(bookingId);
        if (booking == null) return false;
        if (!isAdmin && booking.UserId != userId) return false;
        if (booking.Status == "Cancelled") return false;

        booking.Status = "Cancelled";
        await repository.SaveChangesAsync();
        cache.Remove(bookingId);
        return true;
    }

    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        var booking = await repository.FindAsync(id);
        if (booking == null) return false;

        booking.Status = status;
        await repository.SaveChangesAsync();
        cache.Remove(id);
        return true;
    }

    public async Task<bool> UpdatePaymentStatusAsync(int id, string paymentStatus)
    {
        var booking = await repository.FindAsync(id);
        if (booking == null) return false;

        booking.PaymentStatus = paymentStatus;
        await repository.SaveChangesAsync();
        cache.Remove(id);
        return true;
    }
}
