namespace HotelBookingAPI.Modules.Booking.Models.DTOs;

public class BookingEditDto
{
    public DateTime? CheckInDate { get; set; }
    public DateTime? CheckOutDate { get; set; }
    public int? NumberOfGuests { get; set; }
    public string? SpecialRequests { get; set; }
}

public class BookingStatusUpdateDto
{
    public string Status { get; set; } = string.Empty;
}

public class PaymentStatusUpdateDto
{
    public string PaymentStatus { get; set; } = string.Empty;
}
