using HotelBookingAPI.Modules.Hotel.Models;
using HotelBookingAPI.Modules.Booking.Models;

namespace HotelBookingAPI.Modules.Room.Models;

public class RoomEntity
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty; // Standard, Deluxe, Suite
    public string Description { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int MaxOccupancy { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string ImageUrl { get; set; } = string.Empty;
    public string Amenities { get; set; } = string.Empty; // comma-separated

    public HotelEntity Hotel { get; set; } = null!;
    public ICollection<BookingEntity> Bookings { get; set; } = new List<BookingEntity>();
}
