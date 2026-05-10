using Microsoft.Extensions.Caching.Memory;

namespace HotelBookingAPI.Modules.Review.CacheManagers;

public class ReviewCacheManager(IMemoryCache cache)
{
    private const string KeyPrefix = "review:hotel:";
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);

    public List<ReviewListDto>? GetByHotel(int hotelId) =>
        cache.TryGetValue(KeyPrefix + hotelId, out List<ReviewListDto>? list) ? list : null;

    public void SetByHotel(int hotelId, List<ReviewListDto> list) =>
        cache.Set(KeyPrefix + hotelId, list, Ttl);

    public void RemoveByHotel(int hotelId) => cache.Remove(KeyPrefix + hotelId);

    public void Invalidate() { /* See HotelCacheManager.Invalidate() */ }
}
