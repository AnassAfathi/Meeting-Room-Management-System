using System.ComponentModel.DataAnnotations;

namespace BesprechungsraumManagementSystem.Entities
{
    public class MaintenanceWindow
    {
        [Key]
        public int Id { get; set; }
        public int RoomId { get; set; }
        public DateTime StartDate { get; set; }= DateTime.UtcNow;
        public DateTime? EndDate { get; set; }
        public string? Reason { get; set; }
        public Room Room { get; set; } = default!;
    }
}
