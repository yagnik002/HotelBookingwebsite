namespace HotelBookingAPI.Modules.Booking.Filters;

public static class BookingFilter
{
    public static IQueryable<BookingEntity> Apply(IQueryable<BookingEntity> query, BookingFilterDto filter)
    {
        if (filter.UserId.HasValue)
            query = query.Where(b => b.UserId == filter.UserId.Value);

        if (filter.RoomId.HasValue)
            query = query.Where(b => b.RoomId == filter.RoomId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(b => b.Status == filter.Status);

        if (!string.IsNullOrWhiteSpace(filter.PaymentStatus))
            query = query.Where(b => b.PaymentStatus == filter.PaymentStatus);

        if (filter.FromDate.HasValue)
            query = query.Where(b => b.CheckInDate >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(b => b.CheckOutDate <= filter.ToDate.Value);

        return query;
    }
}
