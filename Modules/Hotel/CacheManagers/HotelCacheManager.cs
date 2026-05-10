using Microsoft.Extensions.Caching.Memory;

namespace HotelBookingAPI.Modules.Hotel.CacheManagers;

public class HotelCacheManager(IMemoryCache cache)
{
    private const string KeyPrefix = "hotel:";
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);

    public HotelListDto? Get(int id) =>
        cache.TryGetValue(KeyPrefix + id, out HotelListDto? dto) ? dto : null;

    public void Set(int id, HotelListDto dto) =>
        cache.Set(KeyPrefix + id, dto, Ttl);

    public void Remove(int id) => cache.Remove(KeyPrefix + id);

    public void Invalidate()
    {
        // For full invalidation, swap IMemoryCache for a tag-aware cache.
        // No-op stub for now; per-id invalidation handled via Remove().
    }
}
