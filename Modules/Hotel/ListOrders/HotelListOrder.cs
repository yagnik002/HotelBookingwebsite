namespace HotelBookingAPI.Modules.Hotel.ListOrders;

/// <summary>
/// Sort specifications for Hotel listings.
/// </summary>
public static class HotelListOrder
{
    public static IQueryable<HotelEntity> ByDefault(IQueryable<HotelEntity> query) =>
        query.OrderByDescending(h => h.StarRating).ThenBy(h => h.Name);

    public static IQueryable<HotelEntity> ByName(IQueryable<HotelEntity> query) =>
        query.OrderBy(h => h.Name);

    public static IQueryable<HotelEntity> ByNewest(IQueryable<HotelEntity> query) =>
        query.OrderByDescending(h => h.CreatedAt);
}
