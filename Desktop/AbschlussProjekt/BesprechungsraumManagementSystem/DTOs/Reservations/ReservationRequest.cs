namespace BesprechungsraumManagementSystem.DTOs.Reservations
{
    public class ReservationRequest
    {
        public int RoomId { get; set; }

        public string Purpose { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }
    }
}
