using MeetingRoomBooking.Data;
using MeetingRoomBooking.DTOs.Rooms;
using MeetingRoomBooking.Models;
using MeetingRoomBooking.Models.Enums;
using MeetingRoomBooking.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Services
{
    public class RoomsService : IRoomsService
    {
        private readonly AppDbContext _context;

        public RoomsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RoomDto>> GetRoomsAsync(RoomFilterDto filter)
        {
            var query = _context.Rooms.AsQueryable();

            // Filter by minimum capacity
            if (filter.MinCapacity.HasValue)
            {
                query = query.Where(room =>
                    room.MaxCapacity >= filter.MinCapacity.Value);
            }

            // Filter by floor
            if (filter.Floor.HasValue)
            {
                query = query.Where(room =>
                    room.Floor == filter.Floor.Value);
            }

            // Filter by equipment
            if (filter.Equipment.HasValue)
            {
                query = query.Where(room =>
                    room.Equipment.Contains(filter.Equipment.Value));
            }

            var rooms = await query
                .Select(room => new RoomDto
                {
                    Id = room.Id,
                    Name = room.Name,
                    Capacity = room.MaxCapacity,
                    Floor = room.Floor,
                    Location = room.Location,
                    Equipment = room.Equipment,
                    Status = room.Status
                })
                .ToListAsync();

            return rooms;
        }

        public async Task<RoomDto?> GetRoomAsync(int id)
        {
            var room = await _context.Rooms
                .Where(r => r.Id == id)
                .Select(r => new RoomDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Capacity = r.MaxCapacity,
                    Floor = r.Floor,
                    Location = r.Location,
                    Equipment = r.Equipment,
                    Status = r.Status
                })
                .FirstOrDefaultAsync();

            return room;
        }

        public async Task<RoomDto> CreateRoomAsync(CreateRoomDto dto)
        {
            var room = new Room
            {
                Name = dto.Name,
                MaxCapacity = dto.MaxCapacity,
                Floor = dto.Floor,
                Location = dto.Location,
                Equipment = dto.Equipment,
                Status = dto.Status
            };

            _context.Rooms.Add(room);

            await _context.SaveChangesAsync();

            return new RoomDto
            {
                Id = room.Id,
                Name = room.Name,
                Capacity = room.MaxCapacity,
                Floor = room.Floor,
                Location = room.Location,
                Equipment = room.Equipment,
                Status = room.Status
            };
        }

        public async Task<bool> UpdateRoomAsync(int id, UpdateRoomDto dto)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return false;

            room.Name = dto.Name;
            room.MaxCapacity = dto.MaxCapacity;
            room.Floor = dto.Floor;
            room.Location = dto.Location;
            room.Equipment = dto.Equipment;
            room.Status = dto.Status;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return false;

            bool hasReservations = await _context.Reservations.AnyAsync(r =>
                r.RoomId == id &&
                r.Status != ReservationStatus.Cancelled);

            if (hasReservations)
            {
                throw new InvalidOperationException(
                    "Room cannot be deleted because it has reservations.");
            }

            _context.Rooms.Remove(room);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}