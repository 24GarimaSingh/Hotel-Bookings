using System.Text.Json.Serialization;

namespace HotelBookingApi.Models;

public enum RoomType
{
    Single,
    Double,
    Deluxe
}

public class Room
{
    public int Id { get; set; }
    public RoomType Type { get; set; }
    public int Capacity { get; set; }

    public int HotelId { get; set; }
    [JsonIgnore]
    public Hotel? Hotel { get; set; }

    public List<Booking> Bookings { get; set; } = new();
}
