using AutoMapper;

namespace HotelBookingAPI.Modules.Hotel.Services;

public class HotelService(
    IHotelRepository repository,
    IMapper mapper,
    HotelCacheManager cache) : IHotelService
{
    public async Task<List<HotelListDto>> GetAllAsync(HotelFilterDto filter)
    {
        var hotels = await repository.QueryAsync(filter);
        return hotels.Select(mapper.Map<HotelListDto>).ToList();
    }

    public async Task<HotelListDto?> GetByIdAsync(int id)
    {
        var cached = cache.Get(id);
        if (cached != null) return cached;

        var hotel = await repository.GetByIdAsync(id);
        if (hotel == null) return null;

        var dto = mapper.Map<HotelListDto>(hotel);
        cache.Set(id, dto);
        return dto;
    }

    public async Task<HotelListDto> CreateAsync(HotelCreateDto dto)
    {
        var hotel = mapper.Map<HotelEntity>(dto);
        await repository.AddAsync(hotel);
        await repository.SaveChangesAsync();
        cache.Invalidate();
        return mapper.Map<HotelListDto>(hotel);
    }

    public async Task<HotelListDto?> UpdateAsync(int id, HotelEditDto dto)
    {
        var hotel = await repository.FindAsync(id);
        if (hotel == null) return null;

        mapper.Map(dto, hotel);
        await repository.SaveChangesAsync();
        cache.Remove(id);
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var hotel = await repository.FindAsync(id);
        if (hotel == null) return false;

        hotel.IsActive = false;
        await repository.SaveChangesAsync();
        cache.Remove(id);
        return true;
    }
}
