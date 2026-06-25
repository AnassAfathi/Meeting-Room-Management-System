using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BesprechungsraumManagementSystem.Context;
using BesprechungsraumManagementSystem.Entities;
using Microsoft.AspNetCore.Authorization;
using BesprechungsraumManagementSystem.DTOs.Rooms;
using BesprechungsraumManagementSystem.Repositories.Interfaces;
using BesprechungsraumManagementSystem.Services.Interfaces;

namespace BesprechungsraumManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoomsController : ControllerBase
    {
        private readonly DataContext _db;
        public readonly ILogger<RoomsController> _logger;
        private readonly IRoomService _roomService;

        public RoomsController(DataContext db, ILogger<RoomsController> logger, IRoomService roomService)
        {
            _db = db;
            _logger = logger;
            _roomService = roomService;
        }
        [HttpGet]
        public async Task<IActionResult> GetRooms([FromQuery] string? type = null, [FromQuery] int page = 1, [FromQuery] int limit = 10)
        {
            var result = await _roomService.GetRoomsAsync(type, page, limit);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = result.Message
                });
            }

            return Ok(result.Data);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRoomById(int id)
        {
            var result = await _roomService.GetRoomByIdAsync(id);

            if (!result.Success)
            {
                return NotFound(new
                {
                    message = result.Message
                });
            }

            return Ok(result.Data);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateRoom([FromBody] RoomRequest request)
        {
            var result = await _roomService.CreateRoomAsync(request);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = result.Message
                });
            }

            return CreatedAtAction(nameof(GetRoomById), new { id = result.RoomId }, new
            {
                message = result.Message,
                roomId = result.RoomId
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRoom(int id, [FromBody] UpdateRoomRequest request)
        {
            var result = await _roomService.UpdateRoomAsync(id, request);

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
                roomId = id
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}/activate")]
        public async Task<IActionResult> ActivateRoom(int id)
        {
            var result = await _roomService.SetRoomActiveStatusAsync(id, true);

            if (!result.Success)
            {
                return NotFound(new
                {
                    message = result.Message
                });
            }

            return Ok(new
            {
                message = result.Message
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}/deactivate")]
        public async Task<IActionResult> DeactivateRoom(int id)
        {
            var result = await _roomService.SetRoomActiveStatusAsync(id, false);

            if (!result.Success)
            {
                return NotFound(new
                {
                    message = result.Message
                });
            }

            return Ok(new
            {
                message = result.Message
            });
        }
    }
}
