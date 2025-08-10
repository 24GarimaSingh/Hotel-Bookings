using HotelBookingApi.Data;
using HotelBookingApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingApi.Services;

public class BookingService
{
    private readonly HotelDbContext _db;
    public BookingService(HotelDbContext db) => _db = db;
    public async Task<Booking> BookRoomAsync(int roomId, DateTime start, DateTime end, int guests)
    {
        if (start >= end) throw new ArgumentException("Start must be before end");

        var room = await _db.Rooms.Include(r => r.Bookings).FirstOrDefaultAsync(r => r.Id == roomId);
        if (room == null) throw new InvalidOperationException("Room not found");
        if (guests > room.Capacity) throw new InvalidOperationException("Too many guests for room capacity");

        var overlap = room.Bookings.Any(b => start < b.EndDate && end > b.StartDate);
        if (overlap) throw new InvalidOperationException("Room is not available for the requested dates");

        var booking = new Booking
        {
            RoomId = roomId,
            StartDate = start,
            EndDate = end,
            Guests = guests,
            BookingReference = GenerateBookingReference()
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        return booking;
    }

    public async Task<Booking?> GetBookingByReferenceAsync(string reference)
    {
        return await _db.Bookings.Include(b => b.Room).ThenInclude(r => r.Hotel)
            .FirstOrDefaultAsync(b => b.BookingReference == reference);
    }

    private string GenerateBookingReference()
    {
        return Guid.NewGuid().ToString("n").Substring(0, 8).ToUpper();
    }
}