using HotelBookingAPI.Models;
using HotelBookingAPI.Modules.Room.Models;

namespace HotelBookingAPI.Modules.Booking.Models;

public class BookingEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int RoomId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int NumberOfGuests { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled, Completed
    public string PaymentStatus { get; set; } = "Unpaid"; // Unpaid, Paid, Refunded
    public string SpecialRequests { get; set; } = string.Empty;
    public DateTime BookedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public RoomEntity Room { get; set; } = null!;
}
