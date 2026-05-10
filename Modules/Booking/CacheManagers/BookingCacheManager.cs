using Microsoft.Extensions.Caching.Memory;

namespace HotelBookingAPI.Modules.Booking.CacheManagers;

public class BookingCacheManager(IMemoryCache cache)
{
    private const string KeyPrefix = "booking:";
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(2);

    public BookingListDto? Get(int id) =>
        cache.TryGetValue(KeyPrefix + id, out BookingListDto? dto) ? dto : null;

    public void Set(int id, BookingListDto dto) => cache.Set(KeyPrefix + id, dto, Ttl);

    public void Remove(int id) => cache.Remove(KeyPrefix + id);

    public void Invalidate() { /* See HotelCacheManager.Invalidate() */ }
}
