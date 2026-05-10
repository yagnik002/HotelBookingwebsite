using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingAPI.Modules.Review.Api;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ReviewsController(IReviewService reviewService) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool IsAdmin => User.IsInRole("Admin");

    [HttpGet("hotel/{hotelId:int}")]
    public async Task<IActionResult> GetByHotel(int hotelId)
        => Ok(await reviewService.GetByHotelAsync(hotelId));

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] ReviewCreateDto dto)
    {
        var review = await reviewService.CreateAsync(CurrentUserId, dto);
        if (review == null)
            return BadRequest(new { message = "You have already reviewed this hotel." });

        return Ok(review);
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await reviewService.DeleteAsync(id, CurrentUserId, IsAdmin);
        return success ? NoContent() : Forbid();
    }
}
