using HotelBookingApi.Services;
using Microsoft.AspNetCore.Mvc;
using HotelBookingApi.DTOs;

namespace HotelBookingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelsController : ControllerBase
{
    private readonly HotelService _hotelService;

    public HotelsController(HotelService hotelService) => _hotelService = hotelService;

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return BadRequest("Name is required");
        var hotel = await _hotelService.FindHotelByNameAsync(name);
        if (hotel == null) return NotFound();
        return Ok(hotel);
    }

    [HttpGet("availability")]
    public async Task<IActionResult> Availability([FromQuery] string hotelName, [FromQuery] DateTime start, [FromQuery] DateTime end, [FromQuery] int guests)
    {
        try
        {
            var list = await _hotelService.FindAvailableRoomsAsync(hotelName, start, end, guests);
            return Ok(list);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
