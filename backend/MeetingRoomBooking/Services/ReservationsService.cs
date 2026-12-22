using MeetingRoomBooking.Configuration;
using MeetingRoomBooking.Data;
using MeetingRoomBooking.DTOs.Reservations;
using MeetingRoomBooking.Models;
using MeetingRoomBooking.Models.Enums;
using MeetingRoomBooking.Services.Exceptions;
using MeetingRoomBooking.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace MeetingRoomBooking.Services
{
    public class ReservationsService : IReservationsService
    {
        private readonly AppDbContext _context;
        private readonly BookingSettings _bookingSettings;

        public ReservationsService(
            AppDbContext context,
            IOptions<BookingSettings> options)
        {
            _context = context;
            _bookingSettings = options.Value;
        }

        public async Task<IEnumerable<ReservationDto>> GetReservationsAsync(
            ReservationFilterDto filter)
        {
            // Validate date range
            if (filter.From.HasValue &&
                filter.To.HasValue &&
                filter.From.Value > filter.To.Value)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.BadRequest,
                    "INVALID_DATE_RANGE",
                    "'From' date must be earlier than or equal to 'To' date.");
            }

            var query = _context.Reservations.AsQueryable();

            if (filter.RoomId.HasValue)
            {
                query = query.Where(r =>
                    r.RoomId == filter.RoomId.Value);
            }

            if (filter.OrganizerId.HasValue)
            {
                query = query.Where(r =>
                    r.OrganizerId == filter.OrganizerId.Value);
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(r =>
                    r.Status == filter.Status.Value);
            }

            // Reservations that overlap the requested date range
            if (filter.From.HasValue)
            {
                query = query.Where(r =>
                    r.PlannedEnd >= filter.From.Value);
            }

            if (filter.To.HasValue)
            {
                query = query.Where(r =>
                    r.PlannedStart <= filter.To.Value);
            }

            return await query
                .OrderBy(r => r.PlannedStart)
                .Select(r => new ReservationDto
                {
                    Id = r.Id,
                    OrganizerId = r.OrganizerId,
                    RoomId = r.RoomId,
                    Title = r.Title,
                    PlannedStart = r.PlannedStart,
                    PlannedEnd = r.PlannedEnd,
                    ParticipantCount = r.ParticipantCount,
                    Status = r.Status
                })
                .ToListAsync();
        }

        public async Task<ReservationDto?> GetReservationAsync(int id)
        {
            return await _context.Reservations
                .Where(r => r.Id == id)
                .Select(r => new ReservationDto
                {
                    Id = r.Id,
                    OrganizerId = r.OrganizerId,
                    RoomId = r.RoomId,
                    Title = r.Title,
                    PlannedStart = r.PlannedStart,
                    PlannedEnd = r.PlannedEnd,
                    ParticipantCount = r.ParticipantCount,
                    Status = r.Status
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ReservationDto> CreateReservationAsync(
            CreateReservationDto dto)
        {
            var reservation = new Reservation
            {
                RoomId = dto.RoomId,
                OrganizerId = dto.OrganizerId,
                Title = dto.Title,
                PlannedStart = dto.PlannedStart,
                PlannedEnd = dto.PlannedEnd,
                ParticipantCount = dto.ParticipantCount
            };

            await ValidateReservationAsync(reservation);

            _context.Reservations.Add(reservation);

            await _context.SaveChangesAsync();

            return MapToDto(reservation);
        }

        public async Task<bool> CancelReservationAsync(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);

            if (reservation == null)
                return false;

            if (reservation.Status != ReservationStatus.Booked)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.Conflict,
                    "INVALID_STATUS",
                    "Only booked reservations can be cancelled.");
            }

            reservation.Status = ReservationStatus.Cancelled;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EndReservationEarlyAsync(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);

            if (reservation == null)
                return false;

            if (reservation.Status != ReservationStatus.Booked)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.Conflict,
                    "INVALID_STATUS",
                    "Only booked reservations can be ended early.");
            }

            var now = DateTime.Now;

            if (now < reservation.PlannedStart ||
                now >= reservation.PlannedEnd)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.BadRequest,
                    "RESERVATION_NOT_IN_PROGRESS",
                    "Only a reservation that is currently in progress can be ended early.");
            }

            reservation.Status = ReservationStatus.Completed;
            reservation.PlannedEnd = now;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateReservationAsync(
            int id,
            UpdateReservationDto dto)
        {
            var existing = await _context.Reservations.FindAsync(id);

            if (existing == null)
                return false;

            if (existing.Status != ReservationStatus.Booked)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.Conflict,
                    "INVALID_STATUS",
                    "Only booked reservations can be updated.");
            }

            // Temporary object for validation
            var candidate = new Reservation
            {
                Id = id,
                RoomId = dto.RoomId,
                OrganizerId = dto.OrganizerId,
                Title = dto.Title,
                PlannedStart = dto.PlannedStart,
                PlannedEnd = dto.PlannedEnd,
                ParticipantCount = dto.ParticipantCount,
                Status = existing.Status
            };

            await ValidateReservationAsync(candidate);

            existing.RoomId = dto.RoomId;
            existing.OrganizerId = dto.OrganizerId;
            existing.Title = dto.Title;
            existing.PlannedStart = dto.PlannedStart;
            existing.PlannedEnd = dto.PlannedEnd;
            existing.ParticipantCount = dto.ParticipantCount;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteReservationAsync(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);

            if (reservation == null)
                return false;

            _context.Reservations.Remove(reservation);

            await _context.SaveChangesAsync();

            return true;
        }

        private async Task ValidateReservationAsync(
            Reservation reservation)
        {
            var now = DateTime.Now;

            // Start must be in the future
            if (reservation.PlannedStart <= now)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.BadRequest,
                    "INVALID_START_TIME",
                    "Reservation start time must be in the future.");
            }

            // End must be after start
            if (reservation.PlannedEnd <= reservation.PlannedStart)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.BadRequest,
                    "INVALID_END_TIME",
                    "Reservation end time must be after start time.");
            }

            // Maximum duration
            var duration =
                reservation.PlannedEnd - reservation.PlannedStart;

            if (duration.TotalDays >
                _bookingSettings.MaxReservationDurationDays)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.BadRequest,
                    "MAX_DURATION_EXCEEDED",
                    $"Reservation duration cannot exceed {_bookingSettings.MaxReservationDurationDays} days.");
            }

            // Booking horizon
            if (reservation.PlannedStart >
                now.AddDays(_bookingSettings.MaxBookingHorizonDays))
            {
                throw new ReservationServiceException(
                    ReservationErrorType.BadRequest,
                    "BOOKING_HORIZON_EXCEEDED",
                    $"Reservation cannot start more than {_bookingSettings.MaxBookingHorizonDays} days in advance.");
            }

            // Room existence
            var room = await _context.Rooms.FindAsync(reservation.RoomId);

            if (room == null)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.NotFound,
                    "ROOM_NOT_FOUND",
                    "Selected room does not exist.");
            }

            // Organizer existence
            var organizer = await _context.Users.FindAsync(
                reservation.OrganizerId);

            if (organizer == null)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.NotFound,
                    "USER_NOT_FOUND",
                    "Selected organizer does not exist.");
            }

            // Active rooms only
            if (room.Status == RoomStatus.Inactive)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.BadRequest,
                    "ROOM_INACTIVE",
                    "Inactive room cannot be booked.");
            }

            // Capacity
            if (reservation.ParticipantCount > room.MaxCapacity)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.BadRequest,
                    "ROOM_CAPACITY_EXCEEDED",
                    $"Room capacity is {room.MaxCapacity} participants.");
            }

            // No overlapping room bookings
            bool roomOccupied = await _context.Reservations.AnyAsync(r =>
                r.Id != reservation.Id &&
                r.RoomId == reservation.RoomId &&
                r.Status == ReservationStatus.Booked &&
                reservation.PlannedStart < r.PlannedEnd &&
                reservation.PlannedEnd > r.PlannedStart);

            if (roomOccupied)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.Conflict,
                    "ROOM_BOOKING_CONFLICT",
                    "Room is already booked during the selected time.");
            }

            // No overlapping organizer bookings
            bool organizerBusy = await _context.Reservations.AnyAsync(r =>
                r.Id != reservation.Id &&
                r.OrganizerId == reservation.OrganizerId &&
                r.Status == ReservationStatus.Booked &&
                reservation.PlannedStart < r.PlannedEnd &&
                reservation.PlannedEnd > r.PlannedStart);

            if (organizerBusy)
            {
                throw new ReservationServiceException(
                    ReservationErrorType.Conflict,
                    "ORGANIZER_BOOKING_CONFLICT",
                    "Organizer already has another meeting at the selected time.");
            }
        }

        private static ReservationDto MapToDto(Reservation reservation)
        {
            return new ReservationDto
            {
                Id = reservation.Id,
                OrganizerId = reservation.OrganizerId,
                RoomId = reservation.RoomId,
                Title = reservation.Title,
                PlannedStart = reservation.PlannedStart,
                PlannedEnd = reservation.PlannedEnd,
                ParticipantCount = reservation.ParticipantCount,
                Status = reservation.Status
            };
        }
    }
}