namespace HotelBookingAPI.Modules.Review.Models.DTOs;

public class ReviewListDto
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
