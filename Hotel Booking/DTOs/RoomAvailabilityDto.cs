namespace HotelBookingApi.DTOs;

public class RoomAvailabilityDto
{
    public int RoomId { get; set; }
    public string RoomType { get; set; } = null!;
    public int Capacity { get; set; }
}