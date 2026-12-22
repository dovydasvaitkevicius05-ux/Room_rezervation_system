
using MeetingRoomBooking.DTOs;
using MeetingRoomBooking.DTOs.Users;
using MeetingRoomBooking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Get all users.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsersAsync()
        {
            var users = await _userService.GetUsersAsync();

            return Ok(users);
        }

        /// <summary>
        /// Get user by ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUserAsync(int id)
        {
            var user = await _userService.GetUserAsync(id);

            if (user == null)
            {
                return CreateError(
                    404,
                    "USER_NOT_FOUND",
                    "User was not found.");
            }

            return Ok(user);
        }

        /// <summary>
        /// Create a new user.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<UserDto>> CreateUserAsync(CreateUserDto dto)
        {
            var result = await _userService.CreateUserAsync(dto);

            return CreatedAtAction(
                nameof(GetUserAsync),
                new { id = result.Id },
                result);
        }

        /// <summary>
        /// Update existing user.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserAsync(int id, UpdateUserDto dto)
        {
            bool updated = await _userService.UpdateUserAsync(id, dto);

            if (!updated)
            {
                return CreateError(
                    404,
                    "USER_NOT_FOUND",
                    "User was not found.");
            }

            return NoContent();
        }

        /// <summary>
        /// Delete user.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserAsync(int id)
        {
            try
            {
                bool deleted = await _userService.DeleteUserAsync(id);

                if (!deleted)
                {
                    return CreateError(
                        404,
                        "USER_NOT_FOUND",
                        "User was not found.");
                }

                return NoContent();
            }
            catch (InvalidOperationException)
            {
                return CreateError(
                    409,
                    "USER_HAS_RESERVATIONS",
                    "User cannot be deleted because they have reservations.");
            }
        }

        /// <summary>
        /// Error message if validation is wrong.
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
