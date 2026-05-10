namespace HotelBookingAPI.Modules.Booking.Models.DTOs;

public class BookingFilterDto
{
    public int? UserId { get; set; }
    public int? RoomId { get; set; }
    public string? Status { get; set; }
    public string? PaymentStatus { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
