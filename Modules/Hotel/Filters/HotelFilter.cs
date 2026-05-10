namespace HotelBookingAPI.Modules.Hotel.Filters;

/// <summary>
/// Pure IQueryable filters for HotelEntity.
/// Keeps query-shaping logic out of the service/repository.
/// </summary>
public static class HotelFilter
{
    public static IQueryable<HotelEntity> Apply(IQueryable<HotelEntity> query, HotelFilterDto filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.City))
            query = query.Where(h => h.City.ToLower().Contains(filter.City.ToLower()));

        if (!string.IsNullOrWhiteSpace(filter.State))
            query = query.Where(h => h.State.ToLower().Contains(filter.State.ToLower()));

        if (filter.MinStarRating.HasValue)
            query = query.Where(h => h.StarRating >= filter.MinStarRating.Value);

        if (filter.CheckIn.HasValue && filter.CheckOut.HasValue)
        {
            var checkIn = filter.CheckIn.Value;
            var checkOut = filter.CheckOut.Value;
            var guests = filter.Guests ?? 1;

            query = query.Where(h => h.Rooms.Any(r =>
                r.IsAvailable &&
                r.MaxOccupancy >= guests &&
                !r.Bookings.Any(b =>
                    b.Status != "Cancelled" &&
                    b.CheckInDate < checkOut &&
                    b.CheckOutDate > checkIn)));
        }

        if (filter.MinPrice.HasValue || filter.MaxPrice.HasValue)
        {
            query = query.Where(h => h.Rooms.Any(r =>
                (!filter.MinPrice.HasValue || r.PricePerNight >= filter.MinPrice.Value) &&
                (!filter.MaxPrice.HasValue || r.PricePerNight <= filter.MaxPrice.Value)));
        }

        return query;
    }
}
