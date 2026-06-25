using BesprechungsraumManagementSystem.Context;
using BesprechungsraumManagementSystem.DTOs.Reservations;
using BesprechungsraumManagementSystem.Entities;
using BesprechungsraumManagementSystem.Repositories.Interfaces;
using BesprechungsraumManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BesprechungsraumManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReservationsController : ControllerBase
    {
        public readonly DataContext _db;
        public readonly ILogger<ReservationsController> _logger;
        private readonly ICurrentUserService _currentUserService;
        private readonly IReservationService _reservationService;
        private readonly IReservationRepository _reservationRepository;

        public ReservationsController(DataContext db, ILogger<ReservationsController> logger, ICurrentUserService currentUserService, IReservationService reservationService, IReservationRepository reservationRepository)
        {
            _db = db;
            _logger = logger;
            _currentUserService = currentUserService;
            _reservationService = reservationService;
            _reservationRepository = reservationRepository;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetReservations()
        {
            var reservations = await _reservationRepository.GetAllReservationsAsync();

            return Ok(reservations);
        }
        [HttpGet("my")]
        public async Task<IActionResult> GetMyReservations()
        {
            var currentUserId = _currentUserService.GetUserId();

            if (currentUserId == null)
            {
                return Unauthorized(new
                {
                    message = "UserId not found in token."
                });
            }

            var reservations = await _db.Reservations
                .Include(r => r.Room)
                .Where(r => r.UserId == currentUserId.Value)
                .ToListAsync();

            return Ok(reservations);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservations([FromBody] ReservationRequest Request)
        {
            var result = await _reservationService
                .CreateReservationAsync(Request);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = result.Message
                });
            }

            return Created("", new
            {
                message = result.Message,
                reservationId = result.ReservationId
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReservation(int id)
        {
            var result = await _reservationService
                .DeleteReservationAsync(id);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = result.Message
                });
            }

            return Ok(new
            {
                message = result.Message,
                reservationId = id
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReservation(int id, [FromBody] ReservationRequest request)
        {
            var result = await _reservationService.UpdateReservationAsync(id, request);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = result.Message
                });
            }

            return Ok(new
            {
                message = result.Message,
                reservationId = id
            });
        }
    }
}
