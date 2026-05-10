using HotelBookingAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingAPI.Modules.Room.Data.Seed;

public static class RoomSeed
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (db.Rooms.Any()) return;

        var firstHotel = await db.Hotels.FirstOrDefaultAsync();
        if (firstHotel == null) return;

        db.Rooms.AddRange(
            new RoomEntity
            {
                HotelId = firstHotel.Id,
                RoomNumber = "101",
                RoomType = "Deluxe",
                Description = "Spacious deluxe room with sea view.",
                PricePerNight = 8500,
                MaxOccupancy = 2,
                ImageUrl = "https://example.com/images/room-101.jpg",
                Amenities = "WiFi, AC, TV, Minibar",
                IsAvailable = true
            },
            new RoomEntity
            {
                HotelId = firstHotel.Id,
                RoomNumber = "201",
                RoomType = "Suite",
                Description = "Premium suite with separate living area.",
                PricePerNight = 15000,
                MaxOccupancy = 4,
                ImageUrl = "https://example.com/images/room-201.jpg",
                Amenities = "WiFi, AC, TV, Minibar, Jacuzzi",
                IsAvailable = true
            }
        );

        await db.SaveChangesAsync();
    }
}
