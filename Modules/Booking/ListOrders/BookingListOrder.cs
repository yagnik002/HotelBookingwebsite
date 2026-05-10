namespace HotelBookingAPI.Modules.Booking.ListOrders;

public static class BookingListOrder
{
    public static IQueryable<BookingEntity> ByDefault(IQueryable<BookingEntity> query) =>
        query.OrderByDescending(b => b.BookedAt);

    public static IQueryable<BookingEntity> ByCheckIn(IQueryable<BookingEntity> query) =>
        query.OrderBy(b => b.CheckInDate);

    public static IQueryable<BookingEntity> ByAmountDesc(IQueryable<BookingEntity> query) =>
        query.OrderByDescending(b => b.TotalAmount);
}
