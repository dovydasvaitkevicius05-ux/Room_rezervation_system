using AutoMapper;
using MeetingRoomBooking.Configuration;
using MeetingRoomBooking.Data;
using MeetingRoomBooking.DTOs.Reservations;
using MeetingRoomBooking.Models;
using MeetingRoomBooking.Models.Enums;
using MeetingRoomBooking.Services;
using MeetingRoomBooking.Services.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace MeetingRoomBooking.Tests
{
    public class ReservationServiceTests
    {
        private static IMapper CreateMapper()
        {
            var configuration = new MapperConfiguration(
                cfg => cfg.AddMaps(typeof(ReservationsService).Assembly),
                NullLoggerFactory.Instance);

            configuration.AssertConfigurationIsValid();

            return configuration.CreateMapper();
        }

        private static ReservationsService CreateService(AppDbContext context)
        {
            var settings = Options.Create(new BookingSettings
            {
                MaxReservationDurationDays = 7,
                MaxBookingHorizonDays = 30
            });

            return new ReservationsService(
                context,
                settings,
                CreateMapper());
        }

        private static CreateReservationDto CreateDto(
            int roomId,
            int organizerId,
            DateTime start,
            DateTime end,
            int participants = 5)
        {
            return new CreateReservationDto
            {
                RoomId = roomId,
                OrganizerId = organizerId,
                Title = "Test meeting",
                PlannedStart = start,
                PlannedEnd = end,
                ParticipantCount = participants
            };
        }

        private static async Task AssertError(
            ReservationsService service,
            CreateReservationDto dto,
            string expectedCode)
        {
            var exception = await Assert.ThrowsAsync<ReservationServiceException>(
                () => service.CreateReservationAsync(dto));

            Assert.Equal(expectedCode, exception.ErrorCode);
        }

        [Fact]
        public async Task CreateReservation_ShouldCreateReservation_WhenDataIsValid()
        {
            using var context = TestHelper.CreateContext();

            var room = TestHelper.AddRoom(context);
            var user = TestHelper.AddUser(context);
            var service = CreateService(context);

            var dto = CreateDto(
                room.Id,
                user.Id,
                TestHelper.Tomorrow(10),
                TestHelper.Tomorrow(11));

            var result = await service.CreateReservationAsync(dto);

            var saved = Assert.Single(context.Reservations);

            Assert.Equal(room.Id, saved.RoomId);
            Assert.Equal(user.Id, saved.OrganizerId);
            Assert.Equal(ReservationStatus.Booked, saved.Status);
            Assert.Equal(dto.PlannedStart, saved.PlannedStart);
            Assert.Equal(dto.PlannedEnd, saved.PlannedEnd);
        }

        [Fact]
        public async Task CreateReservation_ShouldFail_WhenRoomDoesNotExist()
        {
            using var context = TestHelper.CreateContext();

            var user = TestHelper.AddUser(context);
            var service = CreateService(context);

            var dto = CreateDto(
                999,
                user.Id,
                TestHelper.Tomorrow(10),
                TestHelper.Tomorrow(11));

            await AssertError(service, dto, "ROOM_NOT_FOUND");

            Assert.Empty(context.Reservations);
        }

        [Fact]
        public async Task CreateReservation_ShouldFail_WhenOrganizerDoesNotExist()
        {
            using var context = TestHelper.CreateContext();

            var room = TestHelper.AddRoom(context);
            var service = CreateService(context);

            var dto = CreateDto(
                room.Id,
                999,
                TestHelper.Tomorrow(10),
                TestHelper.Tomorrow(11));

            await AssertError(service, dto, "USER_NOT_FOUND");

            Assert.Empty(context.Reservations);
        }

        [Fact]
        public async Task CreateReservation_ShouldFail_WhenRoomIsInactive()
        {
            using var context = TestHelper.CreateContext();

            var room = TestHelper.AddRoom(
                context,
                status: RoomStatus.Inactive);

            var user = TestHelper.AddUser(context);
            var service = CreateService(context);

            var dto = CreateDto(
                room.Id,
                user.Id,
                TestHelper.Tomorrow(10),
                TestHelper.Tomorrow(11));

            await AssertError(service, dto, "ROOM_INACTIVE");

            Assert.Empty(context.Reservations);
        }

        [Fact]
        public async Task CreateReservation_ShouldFail_WhenStartDateIsInPast()
        {
            using var context = TestHelper.CreateContext();

            var room = TestHelper.AddRoom(context);
            var user = TestHelper.AddUser(context);
            var service = CreateService(context);

            var start = DateTime.Now.AddHours(-2);

            var dto = CreateDto(
                room.Id,
                user.Id,
                start,
                start.AddHours(1));

            await AssertError(service, dto, "INVALID_START_TIME");

            Assert.Empty(context.Reservations);
        }

        [Fact]
        public async Task CreateReservation_ShouldFail_WhenEndBeforeStart()
        {
            using var context = TestHelper.CreateContext();

            var room = TestHelper.AddRoom(context);
            var user = TestHelper.AddUser(context);
            var service = CreateService(context);

            var start = TestHelper.Tomorrow(11);

            var dto = CreateDto(
                room.Id,
                user.Id,
                start,
                start.AddHours(-1));

            await AssertError(service, dto, "INVALID_END_TIME");

            Assert.Empty(context.Reservations);
        }

        [Fact]
        public async Task CreateReservation_ShouldFail_WhenRoomAlreadyBooked()
        {
            using var context = TestHelper.CreateContext();

            var room = TestHelper.AddRoom(context);
            var firstUser = TestHelper.AddUser(context);
            var secondUser = TestHelper.AddUser(context, "Petras", "Petraitis");

            TestHelper.AddReservation(
                context,
                room.Id,
                firstUser.Id,
                TestHelper.Tomorrow(10),
                TestHelper.Tomorrow(11));

            var service = CreateService(context);

            var dto = CreateDto(
                room.Id,
                secondUser.Id,
                TestHelper.Tomorrow(10, 30),
                TestHelper.Tomorrow(11, 30));

            await AssertError(service, dto, "ROOM_BOOKING_CONFLICT");

            Assert.Single(context.Reservations);
        }

        [Fact]
        public async Task CreateReservation_ShouldFail_WhenOrganizerHasAnotherMeeting()
        {
            using var context = TestHelper.CreateContext();

            var firstRoom = TestHelper.AddRoom(context, "Room A");
            var secondRoom = TestHelper.AddRoom(context, "Room B");
            var user = TestHelper.AddUser(context);

            TestHelper.AddReservation(
                context,
                firstRoom.Id,
                user.Id,
                TestHelper.Tomorrow(10),
                TestHelper.Tomorrow(11));

            var service = CreateService(context);

            var dto = CreateDto(
                secondRoom.Id,
                user.Id,
                TestHelper.Tomorrow(10, 30),
                TestHelper.Tomorrow(11, 30));

            await AssertError(service, dto, "ORGANIZER_BOOKING_CONFLICT");

            Assert.Single(context.Reservations);
        }

        [Fact]
        public async Task CancelReservation_ShouldChangeStatusToCancelled()
        {
            using var context = TestHelper.CreateContext();

            var room = TestHelper.AddRoom(context);
            var user = TestHelper.AddUser(context);

            var reservation = TestHelper.AddReservation(
                context,
                room.Id,
                user.Id,
                TestHelper.Tomorrow(10),
                TestHelper.Tomorrow(11));

            var service = CreateService(context);

            var result = await service.CancelReservationAsync(reservation.Id);

            Assert.True(result);

            var saved = await context.Reservations.FindAsync(reservation.Id);

            Assert.NotNull(saved);
            Assert.Equal(ReservationStatus.Cancelled, saved.Status);
        }

        [Fact]
        public async Task CancelReservation_ShouldReturnFalse_WhenReservationDoesNotExist()
        {
            using var context = TestHelper.CreateContext();

            var service = CreateService(context);

            var result = await service.CancelReservationAsync(999);

            Assert.False(result);
        }

        [Fact]
        public async Task EndEarly_ShouldSetReservationAsCompleted()
        {
            using var context = TestHelper.CreateContext();

            var room = TestHelper.AddRoom(context);
            var user = TestHelper.AddUser(context);

            var originalEnd = DateTime.Now.AddHours(1);

            var reservation = TestHelper.AddReservation(
                context,
                room.Id,
                user.Id,
                DateTime.Now.AddMinutes(-30),
                originalEnd);

            var service = CreateService(context);

            var before = DateTime.Now;

            var result = await service.EndReservationEarlyAsync(reservation.Id);

            var after = DateTime.Now;

            Assert.True(result);

            var saved = await context.Reservations.FindAsync(reservation.Id);

            Assert.NotNull(saved);
            Assert.Equal(ReservationStatus.Completed, saved.Status);
            Assert.True(saved.PlannedEnd >= before && saved.PlannedEnd <= after);
            Assert.True(saved.PlannedEnd < originalEnd);
        }

        [Theory]
        [InlineData(60, 120)]
        [InlineData(-120, -60)]
        public async Task EndEarly_ShouldFail_WhenReservationNotInProgress(
            int startOffsetMinutes,
            int endOffsetMinutes)
        {
            using var context = TestHelper.CreateContext();

            var room = TestHelper.AddRoom(context);
            var user = TestHelper.AddUser(context);

            var start = DateTime.Now.AddMinutes(startOffsetMinutes);
            var end = DateTime.Now.AddMinutes(endOffsetMinutes);

            var reservation = TestHelper.AddReservation(
                context,
                room.Id,
                user.Id,
                start,
                end);

            var service = CreateService(context);

            var exception = await Assert.ThrowsAsync<ReservationServiceException>(
                () => service.EndReservationEarlyAsync(reservation.Id));

            Assert.Equal("RESERVATION_NOT_IN_PROGRESS", exception.ErrorCode);

            var saved = await context.Reservations.FindAsync(reservation.Id);

            Assert.NotNull(saved);
            Assert.Equal(ReservationStatus.Booked, saved.Status);
            Assert.Equal(end, saved.PlannedEnd);
        }
    }
}