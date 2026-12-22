using AutoMapper;
using AutoMapper.QueryableExtensions;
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
        private readonly IMapper _mapper;

        public RoomsService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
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

            return await query
                .ProjectTo<RoomDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<RoomDto?> GetRoomAsync(int id)
        {
            return await _context.Rooms
                .Where(r => r.Id == id)
                .ProjectTo<RoomDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<RoomDto> CreateRoomAsync(CreateRoomDto dto)
        {
            var room = _mapper.Map<Room>(dto);

            _context.Rooms.Add(room);

            await _context.SaveChangesAsync();

            return _mapper.Map<RoomDto>(room);
        }

        public async Task<bool> UpdateRoomAsync(
            int id,
            UpdateRoomDto dto)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return false;

            _mapper.Map(dto, room);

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