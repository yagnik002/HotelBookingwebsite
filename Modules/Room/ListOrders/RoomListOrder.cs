namespace HotelBookingAPI.Modules.Room.ListOrders;

public static class RoomListOrder
{
    public static IQueryable<RoomEntity> ByDefault(IQueryable<RoomEntity> query) =>
        query.OrderBy(r => r.PricePerNight);

    public static IQueryable<RoomEntity> ByPriceDesc(IQueryable<RoomEntity> query) =>
        query.OrderByDescending(r => r.PricePerNight);

    public static IQueryable<RoomEntity> ByOccupancy(IQueryable<RoomEntity> query) =>
        query.OrderByDescending(r => r.MaxOccupancy);
}
