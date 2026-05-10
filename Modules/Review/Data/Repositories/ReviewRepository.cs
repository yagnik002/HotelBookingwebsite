using HotelBookingAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingAPI.Modules.Review.Data.Repositories;

public interface IReviewRepository
{
    Task<List<ReviewEntity>> GetByHotelAsync(int hotelId);
    Task<bool> HasReviewedAsync(int hotelId, int userId);
    Task<ReviewEntity?> FindAsync(int id);
    Task AddAsync(ReviewEntity review);
    Task LoadUserAsync(ReviewEntity review);
    void Remove(ReviewEntity review);
    Task SaveChangesAsync();
}

public class ReviewRepository(AppDbContext db) : IReviewRepository
{
    public async Task<List<ReviewEntity>> GetByHotelAsync(int hotelId)
    {
        IQueryable<ReviewEntity> query = db.Reviews
            .Include(r => r.User)
            .Where(r => r.HotelId == hotelId);

        return await ReviewListOrder.ByDefault(query).ToListAsync();
    }

    public async Task<bool> HasReviewedAsync(int hotelId, int userId) =>
        await db.Reviews.AnyAsync(r => r.HotelId == hotelId && r.UserId == userId);

    public async Task<ReviewEntity?> FindAsync(int id) => await db.Reviews.FindAsync(id);

    public async Task AddAsync(ReviewEntity review) => await db.Reviews.AddAsync(review);

    public async Task LoadUserAsync(ReviewEntity review) =>
        await db.Entry(review).Reference(r => r.User).LoadAsync();

    public void Remove(ReviewEntity review) => db.Reviews.Remove(review);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
