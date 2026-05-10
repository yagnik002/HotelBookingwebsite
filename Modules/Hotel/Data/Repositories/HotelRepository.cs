using HotelBookingAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingAPI.Modules.Hotel.Data.Repositories;

public interface IHotelRepository
{
    Task<List<HotelEntity>> QueryAsync(HotelFilterDto filter);
    Task<HotelEntity?> GetByIdAsync(int id);
    Task<HotelEntity?> FindAsync(int id);
    Task AddAsync(HotelEntity hotel);
    Task SaveChangesAsync();
}

public class HotelRepository(AppDbContext db) : IHotelRepository
{
    public async Task<List<HotelEntity>> QueryAsync(HotelFilterDto filter)
    {
        IQueryable<HotelEntity> query = db.Hotels
            .Include(h => h.Rooms)
            .Include(h => h.Reviews)
            .Where(h => h.IsActive);

        query = HotelFilter.Apply(query, filter);
        query = HotelListOrder.ByDefault(query);

        return await query.ToListAsync();
    }

    public async Task<HotelEntity?> GetByIdAsync(int id) =>
        await db.Hotels
            .Include(h => h.Rooms)
            .Include(h => h.Reviews)
            .FirstOrDefaultAsync(h => h.Id == id && h.IsActive);

    public async Task<HotelEntity?> FindAsync(int id) => await db.Hotels.FindAsync(id);

    public async Task AddAsync(HotelEntity hotel) => await db.Hotels.AddAsync(hotel);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
