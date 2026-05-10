namespace HotelBookingAPI.Modules.Review.ListOrders;

public static class ReviewListOrder
{
    public static IQueryable<ReviewEntity> ByDefault(IQueryable<ReviewEntity> query) =>
        query.OrderByDescending(r => r.CreatedAt);

    public static IQueryable<ReviewEntity> ByRatingDesc(IQueryable<ReviewEntity> query) =>
        query.OrderByDescending(r => r.Rating);
}
