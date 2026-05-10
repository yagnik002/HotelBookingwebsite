using HotelBookingAPI.Models;
using HotelBookingAPI.Modules.Hotel.Models;

namespace HotelBookingAPI.Modules.Review.Models;

public class ReviewEntity
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public int UserId { get; set; }
    public int Rating { get; set; } // 1-5
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public HotelEntity Hotel { get; set; } = null!;
    public User User { get; set; } = null!;
}
