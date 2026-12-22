using MeetingRoomBooking.DTOs.RoomUsage;
using MeetingRoomBooking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsUsageController : ControllerBase
    {
        private readonly IRoomsUsageService _roomsUsageService;

        public RoomsUsageController(IRoomsUsageService roomsUsageService)
        {
            _roomsUsageService = roomsUsageService;
        }

        /// <summary>
        /// Most popular rooms.
        /// Counts reservations except cancelled ones.
        /// </summary>
        [HttpGet("most-popular")]
        public async Task<ActionResult<IEnumerable<RoomUsageDto>>> GetMostPopularRoomsAsync()
        {
            var rooms = await _roomsUsageService.GetMostPopularRoomsAsync();

            return Ok(rooms);
        }

        /// <summary>
        /// Most cancelled rooms.
        /// Shows active and cancelled reservation counts.
        /// </summary>
        [HttpGet("most-canceled")]
        public async Task<ActionResult<IEnumerable<RoomUsageDto>>> GetMostCanceledRoomsAsync()
        {
            var rooms = await _roomsUsageService.GetMostCanceledRoomsAsync();

            return Ok(rooms);
        }
    }
}