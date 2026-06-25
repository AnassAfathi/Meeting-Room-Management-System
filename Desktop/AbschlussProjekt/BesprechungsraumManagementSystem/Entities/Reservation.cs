using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BesprechungsraumManagementSystem.Entities
{
    public class Reservation
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int RoomId { get; set; }
        public string? Purpose { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public Status Status { get; set; }
        public int Quantity { get; set; } = 1;
        public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        [JsonIgnore]
        public User? User { get; set; }
        [JsonIgnore]
        public Room? Room { get; set; }
    }
}
