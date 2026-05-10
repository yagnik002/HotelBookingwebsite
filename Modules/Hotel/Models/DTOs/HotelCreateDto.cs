namespace HotelBookingAPI.Modules.Hotel.Models.DTOs;

public class HotelCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PinCode { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public double StarRating { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}
