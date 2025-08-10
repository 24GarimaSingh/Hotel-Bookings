using HotelBookingApi.Models;

namespace HotelBookingApi.Data;

public static class DbSeeder
{
    public static void Seed(HotelDbContext db)
    {
        if (db.Hotels.Any()) return;

        // Create a sample hotel with 6 rooms (2 single, 2 double, 2 deluxe)
        var hotel = new Hotel
        {
            Name = "Sample Hotel",
            Rooms = new List<Room>
            {
                new Room { Type = RoomType.Single, Capacity = 1 },
                new Room { Type = RoomType.Single, Capacity = 1 },
                new Room { Type = RoomType.Double, Capacity = 2 },
                new Room { Type = RoomType.Double, Capacity = 2 },
                new Room { Type = RoomType.Deluxe, Capacity = 3 },
                new Room { Type = RoomType.Deluxe, Capacity = 3 }
            }
        };

        db.Hotels.Add(hotel);
        db.SaveChanges();
    }

    public static void Reset(HotelDbContext db)
    {
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
    }
}
