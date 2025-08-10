using System.ComponentModel.DataAnnotations;

namespace HotelBookingApi.Models;

public class Hotel
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = null!;
    public List<Room> Rooms { get; set; } = new();
}