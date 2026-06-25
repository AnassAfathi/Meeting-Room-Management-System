using BesprechungsraumManagementSystem.DTOs.Rooms;

namespace BesprechungsraumManagementSystem.Repositories.Interfaces
{
    public interface IRoomRepository
    {
        Task AddAsync(Room room);
        Task SaveChangesAsync();
        Task<(List<RoomResponse> Items, int TotalItems)> GetRoomsAsync(string? type, int page, int limit);
        Task<RoomResponse?> GetRoomByIdAsync(int id);
        Task<Room?> GetEntityByIdAsync(int id);
    }
}
