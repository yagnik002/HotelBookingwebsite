namespace HotelBookingAPI.Modules.Room.Filters;

public static class RoomFilter
{
    /// <summary>Filters rooms that are free between the given dates.</summary>
    public static IQueryable<RoomEntity> ByDates(IQueryable<RoomEntity> query, DateTime? checkIn, DateTime? checkOut)
    {
        if (!checkIn.HasValue || !checkOut.HasValue) return query;

        var ci = checkIn.Value;
        var co = checkOut.Value;

        return query.Where(r => !r.Bookings.Any(b =>
            b.Status != "Cancelled" &&
            b.CheckInDate < co &&
            b.CheckOutDate > ci));
    }

    public static IQueryable<RoomEntity> Apply(IQueryable<RoomEntity> query, RoomFilterDto filter)
    {
        if (filter.HotelId.HasValue)
            query = query.Where(r => r.HotelId == filter.HotelId.Value);

        if (!string.IsNullOrWhiteSpace(filter.RoomType))
            query = query.Where(r => r.RoomType == filter.RoomType);

        if (filter.MinPrice.HasValue)
            query = query.Where(r => r.PricePerNight >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(r => r.PricePerNight <= filter.MaxPrice.Value);

        if (filter.MinOccupancy.HasValue)
            query = query.Where(r => r.MaxOccupancy >= filter.MinOccupancy.Value);

        return ByDates(query, filter.CheckIn, filter.CheckOut);
    }
}
