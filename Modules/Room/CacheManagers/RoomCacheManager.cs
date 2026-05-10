using Microsoft.Extensions.Caching.Memory;

namespace HotelBookingAPI.Modules.Room.CacheManagers;

public class RoomCacheManager(IMemoryCache cache)
{
    private const string KeyPrefix = "room:";
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);

    public RoomListDto? Get(int id) =>
        cache.TryGetValue(KeyPrefix + id, out RoomListDto? dto) ? dto : null;

    public void Set(int id, RoomListDto dto) => cache.Set(KeyPrefix + id, dto, Ttl);

    public void Remove(int id) => cache.Remove(KeyPrefix + id);

    public void Invalidate() { /* See HotelCacheManager.Invalidate() */ }
}
