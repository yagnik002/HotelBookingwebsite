namespace HotelBookingAPI.Modules.Review.Models.DTOs;

public class ReviewFilterDto
{
    public int? HotelId { get; set; }
    public int? UserId { get; set; }
    public int? MinRating { get; set; }
    public int? MaxRating { get; set; }
}
