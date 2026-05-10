namespace HotelBookingAPI.Modules.Room.Models.DTOs;

public class RoomCreateDto
{
    public int HotelId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int MaxOccupancy { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Amenities { get; set; } = string.Empty;
}
