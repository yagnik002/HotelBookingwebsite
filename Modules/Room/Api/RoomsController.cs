using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingAPI.Modules.Room.Api;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RoomsController(IRoomService roomService) : ControllerBase
{
    [HttpGet("hotel/{hotelId:int}")]
    public async Task<IActionResult> GetByHotel(int hotelId, [FromQuery] DateTime? checkIn, [FromQuery] DateTime? checkOut)
        => Ok(await roomService.GetByHotelAsync(hotelId, checkIn, checkOut));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var room = await roomService.GetByIdAsync(id);
        return room == null ? NotFound() : Ok(room);
    }

    [HttpPost]
    [Authorize(Roles = RoomPermission.Manage)]
    public async Task<IActionResult> Create([FromBody] RoomCreateDto dto)
    {
        var room = await roomService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = RoomPermission.Manage)]
    public async Task<IActionResult> Update(int id, [FromBody] RoomEditDto dto)
    {
        var room = await roomService.UpdateAsync(id, dto);
        return room == null ? NotFound() : Ok(room);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoomPermission.Manage)]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await roomService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }
}
