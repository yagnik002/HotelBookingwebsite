using HotelBookingAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingAPI.Modules.Room.Data.Repositories;

public interface IRoomRepository
{
    Task<List<RoomEntity>> QueryByHotelAsync(int hotelId, DateTime? checkIn, DateTime? checkOut);
    Task<RoomEntity?> GetByIdAsync(int id);
    Task<RoomEntity?> FindAsync(int id);
    Task AddAsync(RoomEntity room);
    void Remove(RoomEntity room);
    Task SaveChangesAsync();
}

public class RoomRepository(AppDbContext db) : IRoomRepository
{
    public async Task<List<RoomEntity>> QueryByHotelAsync(int hotelId, DateTime? checkIn, DateTime? checkOut)
    {
        IQueryable<RoomEntity> query = db.Rooms
            .Include(r => r.Hotel)
            .Include(r => r.Bookings)
            .Where(r => r.HotelId == hotelId && r.IsAvailable);

        query = RoomFilter.ByDates(query, checkIn, checkOut);
        query = RoomListOrder.ByDefault(query);

        return await query.ToListAsync();
    }

    public async Task<RoomEntity?> GetByIdAsync(int id) =>
        await db.Rooms
            .Include(r => r.Hotel)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<RoomEntity?> FindAsync(int id) => await db.Rooms.FindAsync(id);

    public async Task AddAsync(RoomEntity room) => await db.Rooms.AddAsync(room);

    public void Remove(RoomEntity room) => db.Rooms.Remove(room);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
