using BesprechungsraumManagementSystem.DTOs.Rooms;

namespace BesprechungsraumManagementSystem.Services.Interfaces
{
    public interface IRoomService
    {
        Task<(bool Success, string Message, int? RoomId)> CreateRoomAsync(RoomRequest request);
        Task<(bool Success, string Message, PagedResponse<RoomResponse>? Data)> GetRoomsAsync(string? type, int page, int limit);
        Task<(bool Success, string Message, RoomResponse? Data)> GetRoomByIdAsync(int id);
        Task<(bool Success, string Message)> UpdateRoomAsync(int id, UpdateRoomRequest request);
        Task<(bool Success, string Message)> SetRoomActiveStatusAsync(int id, bool isActive);
    }
}
