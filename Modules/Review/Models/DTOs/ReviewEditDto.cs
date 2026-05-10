namespace HotelBookingAPI.Modules.Review.Models.DTOs;

public class ReviewEditDto
{
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}
