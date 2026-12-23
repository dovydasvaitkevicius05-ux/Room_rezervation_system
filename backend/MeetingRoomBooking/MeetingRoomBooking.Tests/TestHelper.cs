
using MeetingRoomBooking.Data;
using MeetingRoomBooking.Models;
using MeetingRoomBooking.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Tests
{
    /// <summary>
    /// Pagalbiniai metodai testams:
    /// InMemory duomenų bazės kūrimas ir testinių duomenų įrašymas.
    /// </summary>
    internal static class TestHelper
    {
        /// <summary>
        /// Sukuria atskirą InMemory duomenų bazę kiekvienam testui.
        /// </summary>
        public static AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        /// <summary>
        /// Sukuria patalpą ir išsaugo ją duomenų bazėje.
        /// </summary>
        public static Room AddRoom(
            AppDbContext context,
            string name = "Room A",
            int maxCapacity = 10,
            int floor = 1,
            RoomStatus status = RoomStatus.Active)
        {
            var room = new Room
            {
                Name = name,
                MaxCapacity = maxCapacity,
                Floor = floor,
                Location = "Test location",
                Status = status
            };

            context.Rooms.Add(room);
            context.SaveChanges();

            return room;
        }

        /// <summary>
        /// Sukuria naudotoją ir išsaugo jį duomenų bazėje.
        /// </summary>
        public static User AddUser(
            AppDbContext context,
            string name = "Jonas",
            string surname = "Jonaitis")
        {
            var user = new User
            {
                Name = name,
                Surname = surname
            };

            context.Users.Add(user);
            context.SaveChanges();

            return user;
        }

        /// <summary>
        /// Sukuria rezervaciją tiesiogiai duomenų bazėje.
        /// </summary>
        public static Reservation AddReservation(
            AppDbContext context,
            int roomId,
            int organizerId,
            DateTime start,
            DateTime end,
            ReservationStatus status = ReservationStatus.Booked,
            int participants = 5)
        {
            var reservation = new Reservation
            {
                RoomId = roomId,
                OrganizerId = organizerId,
                Title = "Test meeting",
                PlannedStart = start,
                PlannedEnd = end,
                ParticipantCount = participants,
                Status = status
            };

            context.Reservations.Add(reservation);
            context.SaveChanges();

            return reservation;
        }

        /// <summary>
        /// Grąžina rytojaus datą nurodytu laiku.
        /// </summary>
        public static DateTime Tomorrow(
            int hour,
            int minute = 0)
        {
            return DateTime.Today
                .AddDays(1)
                .AddHours(hour)
                .AddMinutes(minute);
        }
    }
}
