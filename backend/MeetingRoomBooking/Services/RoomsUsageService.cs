using MeetingRoomBooking.Data;
using MeetingRoomBooking.DTOs.RoomUsage;
using MeetingRoomBooking.Models.Enums;
using MeetingRoomBooking.Services.Interfaces;
using Microsoft.EntityFrameworkCore;



namespace MeetingRoomBooking.Services
{
    public class RoomsUsageService : IRoomsUsageService
    {
        private const int MostCancelledRoomsLimit = 5;

        private readonly AppDbContext _context;

        public RoomsUsageService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<RoomUsageDto>> GetMostPopularRoomsAsync()
        {
            var rooms = await _context.Rooms
                .Select(room => new RoomUsageDto
                {
                    RoomId = room.Id,
                    RoomName = room.Name,
                    Capacity = room.MaxCapacity,
                    Floor = room.Floor,
                    Location = room.Location,
                    Equipment = room.Equipment,
                    Status = room.Status,

                    ReservationCount =
                        _context.Reservations.Count(r =>
                            r.RoomId == room.Id &&
                            r.Status != ReservationStatus.Cancelled),

                    CancelledReservationCount =
                        _context.Reservations.Count(r =>
                            r.RoomId == room.Id &&
                            r.Status == ReservationStatus.Cancelled)
                })
                .OrderByDescending(r => r.ReservationCount)
                .ThenBy(r => r.CancelledReservationCount)
                .ToListAsync();

            return rooms;
        }

        public async Task<IEnumerable<RoomUsageDto>> GetMostCanceledRoomsAsync()
        {
            var rooms = await _context.Rooms
                .Select(room => new RoomUsageDto
                {
                    RoomId = room.Id,
                    RoomName = room.Name,
                    Capacity = room.MaxCapacity,
                    Floor = room.Floor,
                    Location = room.Location,
                    Equipment = room.Equipment,
                    Status = room.Status,

                    ReservationCount =
                        _context.Reservations.Count(r =>
                            r.RoomId == room.Id &&
                            r.Status != ReservationStatus.Cancelled),

                    CancelledReservationCount =
                        _context.Reservations.Count(r =>
                            r.RoomId == room.Id &&
                            r.Status == ReservationStatus.Cancelled)
                })
                .OrderByDescending(r => r.CancelledReservationCount)
                .ThenByDescending(r => r.ReservationCount)
                .Take(MostCancelledRoomsLimit)
                .ToListAsync();

            return rooms;
        }
    }
}
