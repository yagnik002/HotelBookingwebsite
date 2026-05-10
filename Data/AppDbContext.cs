using HotelBookingAPI.Models;
using HotelBookingAPI.Modules.Hotel.Models;
using HotelBookingAPI.Modules.Room.Models;
using HotelBookingAPI.Modules.Booking.Models;
using HotelBookingAPI.Modules.Review.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<HotelEntity> Hotels => Set<HotelEntity>();
    public DbSet<RoomEntity> Rooms => Set<RoomEntity>();
    public DbSet<BookingEntity> Bookings => Set<BookingEntity>();
    public DbSet<ReviewEntity> Reviews => Set<ReviewEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // User config (kept here since User isn't a module).
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Pull EF entity configurations from each module
        // (HotelConfiguration, RoomConfiguration, BookingConfiguration, ReviewConfiguration).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
