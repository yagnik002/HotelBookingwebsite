using HotelBookingAPI.Data;
using HotelBookingAPI.Modules.Room.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingAPI.Modules.Booking.Data.Repositories;

public interface IBookingRepository
{
    Task<RoomEntity?> GetRoomWithBookingsAsync(int roomId);
    Task<List<BookingEntity>> GetByUserAsync(int userId);
    Task<List<BookingEntity>> GetAllAsync();
    Task<BookingEntity?> GetByIdAsync(int id);
    Task<BookingEntity?> FindAsync(int id);
    Task AddAsync(BookingEntity booking);
    Task SaveChangesAsync();
}

public class BookingRepository(AppDbContext db) : IBookingRepository
{
    public async Task<RoomEntity?> GetRoomWithBookingsAsync(int roomId) =>
        await db.Rooms
            .Include(r => r.Hotel)
            .Include(r => r.Bookings)
            .FirstOrDefaultAsync(r => r.Id == roomId);

    public async Task<List<BookingEntity>> GetByUserAsync(int userId)
    {
        IQueryable<BookingEntity> query = db.Bookings
            .Include(b => b.Room).ThenInclude(r => r.Hotel)
            .Include(b => b.User)
            .Where(b => b.UserId == userId);

        return await BookingListOrder.ByDefault(query).ToListAsync();
    }

    public async Task<List<BookingEntity>> GetAllAsync()
    {
        IQueryable<BookingEntity> query = db.Bookings
            .Include(b => b.Room).ThenInclude(r => r.Hotel)
            .Include(b => b.User);

        return await BookingListOrder.ByDefault(query).ToListAsync();
    }

    public async Task<BookingEntity?> GetByIdAsync(int id) =>
        await db.Bookings
            .Include(b => b.Room).ThenInclude(r => r.Hotel)
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<BookingEntity?> FindAsync(int id) => await db.Bookings.FindAsync(id);

    public async Task AddAsync(BookingEntity booking) => await db.Bookings.AddAsync(booking);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
