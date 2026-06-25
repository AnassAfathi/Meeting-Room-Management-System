using BesprechungsraumManagementSystem.DTOs.Rooms;
using BesprechungsraumManagementSystem.Entities;
using BesprechungsraumManagementSystem.Repositories.Interfaces;
using BesprechungsraumManagementSystem.Services.Interfaces;

namespace BesprechungsraumManagementSystem.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;

    public RoomService(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public async Task<(bool Success, string Message, int? RoomId)> CreateRoomAsync(RoomRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return (false, "Room name is required.", null);

        if (string.IsNullOrWhiteSpace(request.Type))
            return (false, "Room type is required.", null);

        if (string.IsNullOrWhiteSpace(request.Location))
            return (false, "Room location is required.", null);

        if (request.Capacity <= 0)
            return (false, "Capacity must be greater than zero.", null);

        if (string.IsNullOrWhiteSpace(request.RoomCode))
            return (false, "Room code is required.", null);

        var room = new Room
        {
            Name = request.Name,
            Type = request.Type,
            Location = request.Location,
            Capacity = request.Capacity,
            RoomCode = request.RoomCode,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _roomRepository.AddAsync(room);
        await _roomRepository.SaveChangesAsync();

        return (true, "Room created successfully.", room.Id);
    }
    public async Task<(bool Success, string Message, PagedResponse<RoomResponse>? Data)> GetRoomsAsync(string? type, int page, int limit)
    {
        if (page <= 0 || limit <= 0)
        {
            return (false, "Page and limit must be greater than zero.", null);
        }

        var result = await _roomRepository.GetRoomsAsync(type, page, limit);

        var totalPages = (int)Math.Ceiling(result.TotalItems / (double)limit);

        var response = new PagedResponse<RoomResponse>
        {
            Message = "Rooms retrieved successfully.",
            Page = page,
            Limit = limit,
            TotalItems = result.TotalItems,
            TotalPages = totalPages,
            Items = result.Items
        };

        return (true, "Rooms retrieved successfully.", response);
    }
    public async Task<(bool Success, string Message, RoomResponse? Data)> GetRoomByIdAsync(int id)
    {
        var room = await _roomRepository.GetRoomByIdAsync(id);

        if (room == null)
        {
            return (false, $"Room with id {id} was not found or is inactive.", null);
        }

        return (true, "Room retrieved successfully.", room);
    }
    public async Task<(bool Success, string Message)> UpdateRoomAsync(int id, UpdateRoomRequest request)
    {
        var room = await _roomRepository.GetEntityByIdAsync(id);

        if (room == null)
        {
            return (false, $"Room with id {id} was not found.");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return (false, "Room name is required.");
        }

        if (request.Capacity <= 0)
        {
            return (false, "Capacity must be greater than zero.");
        }

        room.Name = request.Name;
        room.Type = request.Type;
        room.Description = request.Description;
        room.Location = request.Location;
        room.Capacity = request.Capacity;
        room.IsActive = request.IsActive;
        room.UpdatedAt = DateTime.UtcNow;

        await _roomRepository.SaveChangesAsync();

        return (true, "Room updated successfully.");
    }
    public async Task<(bool Success, string Message)> SetRoomActiveStatusAsync(int id, bool isActive)
    {
        var room = await _roomRepository.GetEntityByIdAsync(id);

        if (room == null)
        {
            return (false, $"Room with id {id} was not found.");
        }

        room.IsActive = isActive;
        room.UpdatedAt = DateTime.UtcNow;

        await _roomRepository.SaveChangesAsync();

        var action = isActive ? "activated" : "deactivated";

        return (true, $"Room with id {id} was {action} successfully.");
    }
}