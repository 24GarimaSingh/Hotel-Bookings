using HotelBookingApi.Data;
using HotelBookingApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingApi.Services;

public class HotelService
{
    private readonly HotelDbContext _db;
    public HotelService(HotelDbContext db) => _db = db;

    public async Task<List<RoomAvailabilityDto>> FindAvailableRoomsAsync(string hotelName, DateTime start, DateTime end, int guests)
    {
        if (start >= end) throw new ArgumentException("Start must be before end");

        var hotel = await _db.Hotels.Include(h => h.Rooms).ThenInclude(r => r.Bookings)
            .FirstOrDefaultAsync(h => h.Name.ToLower() == hotelName.ToLower());

        if (hotel == null) return new List<RoomAvailabilityDto>();

        var available = new List<RoomAvailabilityDto>();

        foreach (var room in hotel.Rooms)
        {
            if (room.Capacity < guests) continue;

            var overlaps = room.Bookings.Any(b => start < b.EndDate && end > b.StartDate);
            if (!overlaps)
            {
                available.Add(new RoomAvailabilityDto
                {
                    RoomId = room.Id,
                    RoomType = room.Type.ToString(),
                    Capacity = room.Capacity
                });
            }
        }

        return available;
    }

    public async Task<HotelBookingApi.Models.Hotel?> FindHotelByNameAsync(string name)
    {
        return await _db.Hotels.Include(h => h.Rooms).FirstOrDefaultAsync(h => h.Name.ToLower() == name.ToLower());
    }
}