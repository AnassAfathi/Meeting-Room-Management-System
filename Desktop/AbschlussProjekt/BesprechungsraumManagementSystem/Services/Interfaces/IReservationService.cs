using BesprechungsraumManagementSystem.DTOs.Reservations;

namespace BesprechungsraumManagementSystem.Services.Interfaces
{
    public interface IReservationService
    {
        Task<(bool Success, string Message)> UpdateReservationAsync(int id, ReservationRequest request);
        Task<(bool Success, string Message)> DeleteReservationAsync(int id);
        Task<(bool Success, string Message, int? ReservationId)> CreateReservationAsync( ReservationRequest request);
    }
}
