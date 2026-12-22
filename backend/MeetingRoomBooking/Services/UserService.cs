using MeetingRoomBooking.Data;
using MeetingRoomBooking.DTOs.Users;
using MeetingRoomBooking.Models;
using MeetingRoomBooking.Models.Enums;
using MeetingRoomBooking.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserDto>> GetUsersAsync()
        {
            var users = await _context.Users
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Surname = u.Surname,
                    ReservationIds = u.OrganizedReservations
                        .Where(r => r.Status == ReservationStatus.Booked)
                        .Select(r => r.Id)
                        .ToList()
                })
                .ToListAsync();

            return users;
        }

        public async Task<UserDto?> GetUserAsync(int id)
        {
            return await _context.Users
                .Where(u => u.Id == id)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Surname = u.Surname,
                    ReservationIds = u.OrganizedReservations
                        .Select(r => r.Id)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
        {
            var user = new User
            {
                Name = dto.Name,
                Surname = dto.Surname
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Surname = user.Surname
            };

            return result;
        }

        public async Task<bool> UpdateUserAsync(int id, UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return false;
            }

            user.Name = dto.Name;
            user.Surname = dto.Surname;

            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return false;

            bool hasReservations = await _context.Reservations.AnyAsync(r =>
                r.OrganizerId == id &&
                r.Status != ReservationStatus.Cancelled);

            if (hasReservations)
                throw new InvalidOperationException(
                    "User cannot be deleted because they have reservations.");

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
