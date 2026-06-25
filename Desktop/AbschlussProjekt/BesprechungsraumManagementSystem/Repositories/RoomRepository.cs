using BesprechungsraumManagementSystem.Context;
using BesprechungsraumManagementSystem.DTOs.Rooms;
using BesprechungsraumManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BesprechungsraumManagementSystem.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly DataContext _db;

    public RoomRepository(DataContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Room room)
    {
        await _db.Rooms.AddAsync(room);
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
    public async Task<(List<RoomResponse> Items, int TotalItems)> GetRoomsAsync(string? type, int page, int limit)
    {
        var query = _db.Rooms
            .AsNoTracking()
            .Where(r => r.IsActive);

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(r => r.Type.ToLower() == type.ToLower());
        }

        var totalItems = await query.CountAsync();

        var skip = (page - 1) * limit;

        var items = await query
            .OrderBy(r => r.Name)
            .Skip(skip)
            .Take(limit)
            .Select(r => new RoomResponse
            {
                Id = r.Id,
                RoomCode = r.RoomCode,
                Name = r.Name,
                Type = r.Type,
                Description = r.Description,
                Location = r.Location,
                Capacity = r.Capacity,
                IsActive = r.IsActive,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            })
            .ToListAsync();

        return (items, totalItems);
    }
    public async Task<RoomResponse?> GetRoomByIdAsync(int id)
    {
        return await _db.Rooms
            .AsNoTracking()
            .Where(r => r.Id == id && r.IsActive)
            .Select(r => new RoomResponse
            {
                Id = r.Id,
                RoomCode = r.RoomCode,
                Name = r.Name,
                Type = r.Type,
                Description = r.Description,
                Location = r.Location,
                Capacity = r.Capacity,
                IsActive = r.IsActive,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }
    public async Task<Room?> GetEntityByIdAsync(int id)
    {
        return await _db.Rooms
            .FirstOrDefaultAsync(r => r.Id == id);
    }
}