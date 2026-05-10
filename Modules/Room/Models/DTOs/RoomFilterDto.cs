namespace HotelBookingAPI.Modules.Room.Models.DTOs;

public class RoomFilterDto
{
    public int? HotelId { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public string? RoomType { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinOccupancy { get; set; }
}
