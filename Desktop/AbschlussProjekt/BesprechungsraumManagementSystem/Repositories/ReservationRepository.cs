using BesprechungsraumManagementSystem.Context;
using BesprechungsraumManagementSystem.DTOs.Reservations;
using BesprechungsraumManagementSystem.Entities;
using BesprechungsraumManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BesprechungsraumManagementSystem.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly DataContext _db;
        public ReservationRepository(DataContext db)
        {
            _db = db;
        }

        public async Task<Reservation?> GetByIdAsync(int id)
        {
            return await _db.Reservations
            .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> HasConflictForUpdateAsync(int reservationId, int roomId, DateTime startTime, DateTime endTime)
        {
            return await _db.Reservations.AnyAsync(r =>
             r.Id != reservationId &&
             r.RoomId == roomId &&
             startTime < r.EndTime &&
             endTime > r.StartTime);
        }
        public async Task AddAsync(Reservation reservation)
        {
            await _db.Reservations.AddAsync(reservation);
        }

        public async Task<bool> RoomExistsAndActiveAsync(int roomId)
        {
            return await _db.Rooms
                    .AnyAsync(r => r.Id == roomId && r.IsActive);
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
        public async Task DeleteAsync(Reservation reservation)
        {
            _db.Reservations.Remove(reservation);

            await Task.CompletedTask;
        }
        public async Task<bool> HasConflictForCreateAsync(int roomId, DateTime startTime, DateTime endTime)
        {
            return await _db.Reservations.AnyAsync(r =>
                r.RoomId == roomId &&
                startTime < r.EndTime &&
                endTime > r.StartTime);
        }
        public async Task<List<ReservationResponse>> GetAllReservationsAsync()
        {
            return await _db.Reservations
                .Include(r => r.Room)
                .Include(r => r.User)
                .Select(r => new ReservationResponse
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    UserName = r.User != null ? r.User.UserName : "",
                    RoomId = r.RoomId,
                    RoomName = r.Room != null ? r.Room.Name : "",
                    Purpose = r.Purpose,
                    StartTime = r.StartTime,
                    EndTime = r.EndTime
                })
                .ToListAsync();
        }
    }
}
