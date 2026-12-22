using MeetingRoomBooking.DTOs;
using MeetingRoomBooking.DTOs.Reservations;
using MeetingRoomBooking.Services.Exceptions;
using MeetingRoomBooking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationsService _reservationsService;

        public ReservationsController(
            IReservationsService reservationsService)
        {
            _reservationsService = reservationsService;
        }

        /// <summary>
        /// Get all reservations.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReservationDto>>>
            GetReservationsAsync([FromQuery] ReservationFilterDto filter)
        {
            try
            {
                var reservations =
                    await _reservationsService.GetReservationsAsync(filter);

                return Ok(reservations);
            }
            catch (ReservationServiceException ex)
            {
                return HandleServiceException(ex);
            }
        }

        /// <summary>
        /// Get reservation by ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ReservationDto>>
            GetReservationAsync(int id)
        {
            var reservation =
                await _reservationsService.GetReservationAsync(id);

            if (reservation == null)
            {
                return CreateError(
                    404,
                    "RESERVATION_NOT_FOUND",
                    "Reservation was not found.");
            }

            return Ok(reservation);
        }

        /// <summary>
        /// Create a new reservation.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ReservationDto>>
            CreateReservationAsync(CreateReservationDto dto)
        {
            try
            {
                var reservation =
                    await _reservationsService.CreateReservationAsync(dto);

                return CreatedAtAction(
                    nameof(GetReservationAsync),
                    new { id = reservation.Id },
                    reservation);
            }
            catch (ReservationServiceException ex)
            {
                return HandleServiceException(ex);
            }
        }

        /// <summary>
        /// Cancel existing reservation.
        /// </summary>
        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> CancelReservationAsync(int id)
        {
            try
            {
                bool cancelled =
                    await _reservationsService.CancelReservationAsync(id);

                if (!cancelled)
                {
                    return CreateError(
                        404,
                        "RESERVATION_NOT_FOUND",
                        "Reservation was not found.");
                }

                return NoContent();
            }
            catch (ReservationServiceException ex)
            {
                return HandleServiceException(ex);
            }
        }

        /// <summary>
        /// End existing reservation early.
        /// </summary>
        [HttpPut("{id}/endEarly")]
        public async Task<IActionResult> EndReservationEarlyAsync(int id)
        {
            try
            {
                bool ended =
                    await _reservationsService.EndReservationEarlyAsync(id);

                if (!ended)
                {
                    return CreateError(
                        404,
                        "RESERVATION_NOT_FOUND",
                        "Reservation was not found.");
                }

                return NoContent();
            }
            catch (ReservationServiceException ex)
            {
                return HandleServiceException(ex);
            }
        }

        /// <summary>
        /// Update existing reservation.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReservationAsync(
            int id,
            UpdateReservationDto dto)
        {
            try
            {
                bool updated =
                    await _reservationsService.UpdateReservationAsync(id, dto);

                if (!updated)
                {
                    return CreateError(
                        404,
                        "RESERVATION_NOT_FOUND",
                        "Reservation was not found.");
                }

                return NoContent();
            }
            catch (ReservationServiceException ex)
            {
                return HandleServiceException(ex);
            }
        }

        /// <summary>
        /// Delete reservation.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReservationAsync(int id)
        {
            bool deleted =
                await _reservationsService.DeleteReservationAsync(id);

            if (!deleted)
            {
                return CreateError(
                    404,
                    "RESERVATION_NOT_FOUND",
                    "Reservation was not found.");
            }

            return NoContent();
        }

        private ActionResult HandleServiceException(
            ReservationServiceException exception)
        {
            int status = exception.ErrorType switch
            {
                ReservationErrorType.BadRequest => 400,
                ReservationErrorType.NotFound => 404,
                ReservationErrorType.Conflict => 409,
                _ => 500
            };

            return CreateError(
                status,
                exception.ErrorCode,
                exception.Message);
        }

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