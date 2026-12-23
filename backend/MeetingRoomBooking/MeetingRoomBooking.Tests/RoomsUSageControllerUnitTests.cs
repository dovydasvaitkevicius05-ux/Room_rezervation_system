
using MeetingRoomBooking.Data;
using MeetingRoomBooking.Models.Enums;
using MeetingRoomBooking.Services;
using Xunit;

namespace MeetingRoomBooking.Tests
{
    /// <summary>
    /// Tests for room usage statistics (most popular rooms).
    /// </summary>
    public class RoomsUsageControllerTests
    {
        // 15
        /// <summary>
        /// Rooms are returned in descending order by reservation count.
        /// Cancelled reservations are excluded from the count
        /// and reported separately.
        /// </summary>
        [Fact]
        public async Task GetMostPopularRooms_ShouldReturnRoomsOrderedByReservationCount()
        {
            // Arrange: create three rooms and one organizer
            using var context = TestHelper.CreateContext();

            var roomA = TestHelper.AddRoom(context, "Room A");
            var roomB = TestHelper.AddRoom(context, "Room B");
            var roomC = TestHelper.AddRoom(context, "Room C");

            var user = TestHelper.AddUser(context);

            // Room A: 1 reservation
            TestHelper.AddReservation(
                context,
                roomA.Id,
                user.Id,
                TestHelper.Tomorrow(8),
                TestHelper.Tomorrow(9));

            // Room B: 3 counted reservations and 1 cancelled reservation
            TestHelper.AddReservation(
                context,
                roomB.Id,
                user.Id,
                TestHelper.Tomorrow(8),
                TestHelper.Tomorrow(9));

            TestHelper.AddReservation(
                context,
                roomB.Id,
                user.Id,
                TestHelper.Tomorrow(10),
                TestHelper.Tomorrow(11));

            TestHelper.AddReservation(
                context,
                roomB.Id,
                user.Id,
                TestHelper.Tomorrow(12),
                TestHelper.Tomorrow(13),
                ReservationStatus.Completed);

            TestHelper.AddReservation(
                context,
                roomB.Id,
                user.Id,
                TestHelper.Tomorrow(14),
                TestHelper.Tomorrow(15),
                ReservationStatus.Cancelled);

            // Room C: 2 reservations
            TestHelper.AddReservation(
                context,
                roomC.Id,
                user.Id,
                TestHelper.Tomorrow(8),
                TestHelper.Tomorrow(9));

            TestHelper.AddReservation(
                context,
                roomC.Id,
                user.Id,
                TestHelper.Tomorrow(10),
                TestHelper.Tomorrow(11));

            var service = new RoomsUsageService(context);

            // Act
            var rooms = (await service.GetMostPopularRoomsAsync()).ToList();

            // Assert: all three rooms are returned
            Assert.Equal(3, rooms.Count);

            // Expected order: Room B (3) -> Room C (2) -> Room A (1)
            Assert.Equal(
                new[] { roomB.Id, roomC.Id, roomA.Id },
                rooms.Select(r => r.RoomId).ToArray());

            Assert.Equal(
                new[] { 3, 2, 1 },
                rooms.Select(r => r.ReservationCount).ToArray());

            // Cancelled reservations are excluded from ReservationCount
            // but reported separately
            Assert.Equal(1, rooms[0].CancelledReservationCount);

            // Other rooms have no cancelled reservations
            Assert.Equal(0, rooms[1].CancelledReservationCount);
            Assert.Equal(0, rooms[2].CancelledReservationCount);
        }
    }
}
