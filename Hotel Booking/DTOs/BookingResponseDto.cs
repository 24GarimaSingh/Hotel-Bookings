namespace HotelBookingApi.DTOs;

public class BookingResponseDto
{
    public string BookingReference { get; set; } = null!;
    public int RoomId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Guests { get; set; }
}
