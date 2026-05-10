using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingAPI.Modules.Hotel.Api;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HotelsController(IHotelService hotelService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] HotelFilterDto filter)
        => Ok(await hotelService.GetAllAsync(filter));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var hotel = await hotelService.GetByIdAsync(id);
        return hotel == null ? NotFound() : Ok(hotel);
    }

    [HttpPost]
    [Authorize(Roles = HotelPermission.Manage)]
    public async Task<IActionResult> Create([FromBody] HotelCreateDto dto)
    {
        var hotel = await hotelService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = hotel.Id }, hotel);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = HotelPermission.Manage)]
    public async Task<IActionResult> Update(int id, [FromBody] HotelEditDto dto)
    {
        var hotel = await hotelService.UpdateAsync(id, dto);
        return hotel == null ? NotFound() : Ok(hotel);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = HotelPermission.Manage)]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await hotelService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }
}
