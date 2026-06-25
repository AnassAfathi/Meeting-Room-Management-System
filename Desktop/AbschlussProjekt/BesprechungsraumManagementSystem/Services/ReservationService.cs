using BesprechungsraumManagementSystem.DTOs.Reservations;
using BesprechungsraumManagementSystem.Entities;
using BesprechungsraumManagementSystem.Repositories.Interfaces;
using BesprechungsraumManagementSystem.Services.Interfaces;

namespace BesprechungsraumManagementSystem.Services;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    private readonly ICurrentUserService _currentUserService;

    public ReservationService(
        IReservationRepository reservationRepository,
        ICurrentUserService currentUserService)
    {
        _reservationRepository = reservationRepository;
        _currentUserService = currentUserService;
    }

    public async Task<(bool Success, string Message)> UpdateReservationAsync(int id, ReservationRequest request)
    {
        var currentUserId = _currentUserService.GetUserId();

        if (currentUserId == null)
            return (false, "UserId not found in token.");

        var reservation = await _reservationRepository.GetByIdAsync(id);

        if (reservation == null)
            return (false, "Reservation not found.");

        if (!_currentUserService.IsInRole("Admin") &&
            reservation.UserId != currentUserId.Value)
        {
            return (false, "You are not allowed to update this reservation.");
        }

        var startTime = DateTime.SpecifyKind(request.StartTime, DateTimeKind.Utc);
        var endTime = DateTime.SpecifyKind(request.EndTime, DateTimeKind.Utc);

        if (endTime <= startTime)
            return (false, "EndTime must be after StartTime.");

        var roomExists = await _reservationRepository
            .RoomExistsAndActiveAsync(request.RoomId);

        if (!roomExists)
            return (false, "Room does not exist or is not active.");

        var hasConflict = await _reservationRepository.HasConflictForUpdateAsync(
            id,
            request.RoomId,
            startTime,
            endTime);

        if (hasConflict)
            return (false, "The room is already reserved for the specified time.");

        reservation.RoomId = request.RoomId;
        reservation.Purpose = request.Purpose;
        reservation.StartTime = startTime;
        reservation.EndTime = endTime;

        await _reservationRepository.SaveChangesAsync();

        return (true, "Reservation updated successfully.");
    }
    public async Task<(bool Success, string Message)> DeleteReservationAsync(int id)
    {
        var currentUserId = _currentUserService.GetUserId();

        if (currentUserId == null)
        {
            return (false, "UserId not found in token.");
        }

        var reservation = await _reservationRepository.GetByIdAsync(id);

        if (reservation == null)
        {
            return (false, "Reservation not found.");
        }

        if (!_currentUserService.IsInRole("Admin") &&
            reservation.UserId != currentUserId.Value)
        {
            return (false, "You are not allowed to delete this reservation.");
        }

        await _reservationRepository.DeleteAsync(reservation);

        await _reservationRepository.SaveChangesAsync();

        return (true, "Reservation successfully deleted.");
    }
    public async Task<(bool Success, string Message, int? ReservationId)> CreateReservationAsync(
    ReservationRequest request)
    {
        var currentUserId = _currentUserService.GetUserId();

        if (currentUserId == null)
        {
            return (false, "UserId not found in token.", null);
        }

        var startTime = DateTime.SpecifyKind(
            request.StartTime,
            DateTimeKind.Utc);

        var endTime = DateTime.SpecifyKind(
            request.EndTime,
            DateTimeKind.Utc);

        if (endTime <= startTime)
        {
            return (false, "EndTime must be after StartTime.", null);
        }

        var roomExists = await _reservationRepository
            .RoomExistsAndActiveAsync(request.RoomId);

        if (!roomExists)
        {
            return (false, "Room does not exist or is not active.", null);
        }

        var hasConflict = await _reservationRepository.HasConflictForCreateAsync(
            request.RoomId,
            startTime,
            endTime);

        if (hasConflict)
        {
            return (false, "The room is already reserved for the specified time.", null);
        }

        var reservation = new Reservation
        {
            RoomId = request.RoomId,
            UserId = currentUserId.Value,
            Purpose = request.Purpose,
            StartTime = startTime,
            EndTime = endTime,
            Status = Status.Confirmed,
            CreatedAt = DateTime.UtcNow
        };

        await _reservationRepository.AddAsync(reservation);

        await _reservationRepository.SaveChangesAsync();

        return (true, "Reservation created successfully.", reservation.Id);
    }

}