namespace HotelBookingAPI.Modules.Hotel.Models.DTOs;

public class HotelFilterDto
{
    public string? City { get; set; }
    public string? State { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public int? Guests { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public double? MinStarRating { get; set; }
}
