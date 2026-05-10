using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingAPI.Modules.Booking.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class BookingsController(IBookingService bookingService) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool IsAdmin => User.IsInRole("Admin");

    [HttpGet]
    [Authorize(Roles = BookingPermission.Manage)]
    public async Task<IActionResult> GetAll()
        => Ok(await bookingService.GetAllAsync());

    [HttpGet("my")]
    public async Task<IActionResult> GetMyBookings()
        => Ok(await bookingService.GetUserBookingsAsync(CurrentUserId));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var booking = await bookingService.GetByIdAsync(id);
        if (booking == null) return NotFound();
        if (!IsAdmin && booking.UserId != CurrentUserId) return Forbid();
        return Ok(booking);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BookingCreateDto dto)
    {
        var booking = await bookingService.CreateAsync(CurrentUserId, dto);
        if (booking == null)
            return BadRequest(new { message = "Room is not available for the selected dates." });

        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var success = await bookingService.CancelAsync(id, CurrentUserId, IsAdmin);
        return success ? NoContent() : BadRequest(new { message = "Cannot cancel this booking." });
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = BookingPermission.Manage)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] BookingStatusUpdateDto dto)
    {
        var success = await bookingService.UpdateStatusAsync(id, dto.Status);
        return success ? NoContent() : NotFound();
    }

    [HttpPatch("{id:int}/payment")]
    [Authorize(Roles = BookingPermission.Manage)]
    public async Task<IActionResult> UpdatePaymentStatus(int id, [FromBody] PaymentStatusUpdateDto dto)
    {
        var success = await bookingService.UpdatePaymentStatusAsync(id, dto.PaymentStatus);
        return success ? NoContent() : NotFound();
    }
}
