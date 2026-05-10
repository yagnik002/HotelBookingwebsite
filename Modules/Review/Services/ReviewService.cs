using AutoMapper;

namespace HotelBookingAPI.Modules.Review.Services;

public class ReviewService(
    IReviewRepository repository,
    IMapper mapper,
    ReviewCacheManager cache) : IReviewService
{
    public async Task<List<ReviewListDto>> GetByHotelAsync(int hotelId)
    {
        var reviews = await repository.GetByHotelAsync(hotelId);
        return reviews.Select(mapper.Map<ReviewListDto>).ToList();
    }

    public async Task<ReviewListDto?> CreateAsync(int userId, ReviewCreateDto dto)
    {
        var alreadyReviewed = await repository.HasReviewedAsync(dto.HotelId, userId);
        if (alreadyReviewed) return null;

        var review = mapper.Map<ReviewEntity>(dto);
        review.UserId = userId;

        await repository.AddAsync(review);
        await repository.SaveChangesAsync();
        await repository.LoadUserAsync(review);

        cache.Invalidate();
        return mapper.Map<ReviewListDto>(review);
    }

    public async Task<bool> DeleteAsync(int id, int userId, bool isAdmin)
    {
        var review = await repository.FindAsync(id);
        if (review == null) return false;
        if (!isAdmin && review.UserId != userId) return false;

        repository.Remove(review);
        await repository.SaveChangesAsync();
        cache.Invalidate();
        return true;
    }
}
