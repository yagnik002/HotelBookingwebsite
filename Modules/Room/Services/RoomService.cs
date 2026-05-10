using AutoMapper;

namespace HotelBookingAPI.Modules.Room.Services;

public class RoomService(
    IRoomRepository repository,
    IMapper mapper,
    RoomCacheManager cache) : IRoomService
{
    public async Task<List<RoomListDto>> GetByHotelAsync(int hotelId, DateTime? checkIn, DateTime? checkOut)
    {
        var rooms = await repository.QueryByHotelAsync(hotelId, checkIn, checkOut);
        return rooms.Select(mapper.Map<RoomListDto>).ToList();
    }

    public async Task<RoomListDto?> GetByIdAsync(int id)
    {
        var cached = cache.Get(id);
        if (cached != null) return cached;

        var room = await repository.GetByIdAsync(id);
        if (room == null) return null;

        var dto = mapper.Map<RoomListDto>(room);
        cache.Set(id, dto);
        return dto;
    }

    public async Task<RoomListDto> CreateAsync(RoomCreateDto dto)
    {
        var room = mapper.Map<RoomEntity>(dto);
        await repository.AddAsync(room);
        await repository.SaveChangesAsync();
        cache.Invalidate();
        return await GetByIdAsync(room.Id) ?? mapper.Map<RoomListDto>(room);
    }

    public async Task<RoomListDto?> UpdateAsync(int id, RoomEditDto dto)
    {
        var room = await repository.FindAsync(id);
        if (room == null) return null;

        // Don't reassign HotelId on edit (keep room under its hotel)
        room.RoomNumber = dto.RoomNumber;
        room.RoomType = dto.RoomType;
        room.Description = dto.Description;
        room.PricePerNight = dto.PricePerNight;
        room.MaxOccupancy = dto.MaxOccupancy;
        room.ImageUrl = dto.ImageUrl;
        room.Amenities = dto.Amenities;

        await repository.SaveChangesAsync();
        cache.Remove(id);
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var room = await repository.FindAsync(id);
        if (room == null) return false;

        repository.Remove(room);
        await repository.SaveChangesAsync();
        cache.Remove(id);
        return true;
    }
}
