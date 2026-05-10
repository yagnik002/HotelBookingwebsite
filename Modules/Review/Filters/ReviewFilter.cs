namespace HotelBookingAPI.Modules.Review.Filters;

public static class ReviewFilter
{
    public static IQueryable<ReviewEntity> Apply(IQueryable<ReviewEntity> query, ReviewFilterDto filter)
    {
        if (filter.HotelId.HasValue)
            query = query.Where(r => r.HotelId == filter.HotelId.Value);

        if (filter.UserId.HasValue)
            query = query.Where(r => r.UserId == filter.UserId.Value);

        if (filter.MinRating.HasValue)
            query = query.Where(r => r.Rating >= filter.MinRating.Value);

        if (filter.MaxRating.HasValue)
            query = query.Where(r => r.Rating <= filter.MaxRating.Value);

        return query;
    }
}
