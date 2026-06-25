using BesprechungsraumManagementSystem.DTOs.Reservations;
using BesprechungsraumManagementSystem.Entities;

namespace BesprechungsraumManagementSystem.Repositories.Interfaces
{
    public interface IReservationRepository
    {
        Task<Reservation?> GetByIdAsync(int id);

        Task<bool> RoomExistsAndActiveAsync(int roomId);

        Task<bool> HasConflictForUpdateAsync(int reservationId, int roomId, DateTime startTime, DateTime endTime);
        Task AddAsync(Reservation reservation);
        Task SaveChangesAsync();
        Task DeleteAsync(Reservation reservation);
        Task<bool> HasConflictForCreateAsync(int roomId, DateTime startTime, DateTime endTime);
        Task<List<ReservationResponse>> GetAllReservationsAsync();
    }
}
