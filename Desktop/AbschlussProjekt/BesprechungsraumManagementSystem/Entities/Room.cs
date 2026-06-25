using BesprechungsraumManagementSystem.Entities;
using System.Text.Json.Serialization;

public class Room
{
    public int Id { get; set; }
    public string RoomCode { get; set; } = string.Empty;

    public string? Name { get; set; }

    public string? Type { get; set; }

    public string? Description { get; set; }

    public string? Location { get; set; }

    public int Capacity { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
    [JsonIgnore]
    public ICollection<Reservation>? Reservations { get; set; } = new List<Reservation>();

    public ICollection<MaintenanceWindow> MaintenanceWindows { get; set; } = new List<MaintenanceWindow>();
}