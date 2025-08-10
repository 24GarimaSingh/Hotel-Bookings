using HotelBookingApi.DTOs;
using HotelBookingApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly BookingService _bookingService;

    public BookingsController(BookingService bookingService) => _bookingService = bookingService;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BookingRequestDto dto)
    {
        try
        {
            var booking = await _bookingService.BookRoomAsync(dto.RoomId, dto.StartDate.Date, dto.EndDate.Date, dto.Guests);
            return Ok(new BookingResponseDto
            {
                BookingReference = booking.BookingReference,
                RoomId = booking.RoomId,
                StartDate = booking.StartDate,
                EndDate = booking.EndDate,
                Guests = booking.Guests
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{reference}")]
    public async Task<IActionResult> GetByReference(string reference)
    {
        var booking = await _bookingService.GetBookingByReferenceAsync(reference);
        if (booking == null) return NotFound();
        return Ok(new BookingResponseDto
        {
            BookingReference = booking.BookingReference,
            RoomId = booking.RoomId,
            StartDate = booking.StartDate,
            EndDate = booking.EndDate,
            Guests = booking.Guests
        });
    }
}
