namespace BesprechungsraumManagementSystem.DTOs.Rooms
{
    public class RoomRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public string RoomCode { get; set; } = string.Empty;
    }
}
