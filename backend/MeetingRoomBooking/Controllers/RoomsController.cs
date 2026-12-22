using MeetingRoomBooking.DTOs;
using MeetingRoomBooking.DTOs.Rooms;
using MeetingRoomBooking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomsService _roomsService;

        public RoomsController(IRoomsService roomsService)
        {
            _roomsService = roomsService;
        }

        /// <summary>
        /// Get all rooms.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomDto>>> GetRoomsAsync(
            [FromQuery] RoomFilterDto filter)
        {
            var rooms = await _roomsService.GetRoomsAsync(filter);

            return Ok(rooms);
        }

        /// <summary>
        /// Get room by ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<RoomDto>> GetRoomAsync(int id)
        {
            var room = await _roomsService.GetRoomAsync(id);

            if (room == null)
            {
                return CreateError(
                    404,
                    "ROOM_NOT_FOUND",
                    "Room was not found.");
            }

            return Ok(room);
        }

        /// <summary>
        /// Create a new room.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<RoomDto>> CreateRoomAsync(
            CreateRoomDto dto)
        {
            var room = await _roomsService.CreateRoomAsync(dto);

            return CreatedAtAction(
                nameof(GetRoomAsync),
                new { id = room.Id },
                room);
        }

        /// <summary>
        /// Update existing room.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoomAsync(
            int id,
            UpdateRoomDto dto)
        {
            bool updated = await _roomsService.UpdateRoomAsync(id, dto);

            if (!updated)
            {
                return CreateError(
                    404,
                    "ROOM_NOT_FOUND",
                    "Room was not found.");
            }

            return NoContent();
        }

        /// <summary>
        /// Delete room.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoomAsync(int id)
        {
            try
            {
                bool deleted = await _roomsService.DeleteRoomAsync(id);

                if (!deleted)
                {
                    return CreateError(
                        404,
                        "ROOM_NOT_FOUND",
                        "Room was not found.");
                }

                return NoContent();
            }
            catch (InvalidOperationException)
            {
                return CreateError(
                    409,
                    "ROOM_HAS_RESERVATIONS",
                    "Room cannot be deleted because it has reservations.");
            }
        }

        /// <summary>
        /// Error response.
        /// </summary>
        private ActionResult CreateError(
            int status,
            string errorCode,
            string message)
        {
            return StatusCode(status, new ErrorResponseDto
            {
                Status = status,
                ErrorCode = errorCode,
                Message = message
            });
        }
    }
}