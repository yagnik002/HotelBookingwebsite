namespace HotelBookingAPI.Modules.Review.Models.DTOs;

public class ReviewCreateDto
{
    public int HotelId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}
