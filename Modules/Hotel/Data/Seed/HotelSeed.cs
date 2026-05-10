using HotelBookingAPI.Data;

namespace HotelBookingAPI.Modules.Hotel.Data.Seed;

public static class HotelSeed
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (db.Hotels.Any()) return;

        db.Hotels.AddRange(
            new HotelEntity
            {
                Name = "The Taj Palace",
                Description = "Luxury heritage hotel in the heart of Mumbai.",
                Address = "Apollo Bunder, Colaba",
                City = "Mumbai",
                State = "Maharashtra",
                PinCode = "400001",
                PhoneNumber = "+91-22-66653366",
                Email = "reservations@tajpalace.com",
                StarRating = 5,
                ImageUrl = "https://example.com/images/taj.jpg",
                IsActive = true
            },
            new HotelEntity
            {
                Name = "Leela Bengaluru",
                Description = "Iconic luxury hotel near MG Road.",
                Address = "23 Old Airport Road",
                City = "Bengaluru",
                State = "Karnataka",
                PinCode = "560008",
                PhoneNumber = "+91-80-25211234",
                Email = "info@theleela.com",
                StarRating = 5,
                ImageUrl = "https://example.com/images/leela.jpg",
                IsActive = true
            }
        );

        await db.SaveChangesAsync();
    }
}
