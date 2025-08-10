using System.ComponentModel.DataAnnotations;

namespace HotelBookingApi.Models;

public class Booking
{
    public int Id { get; set; }

    [Required]
    public string BookingReference { get; set; } = null!; // unique

    public int RoomId { get; set; }
    public Room? Room { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int Guests { get; set; }
}