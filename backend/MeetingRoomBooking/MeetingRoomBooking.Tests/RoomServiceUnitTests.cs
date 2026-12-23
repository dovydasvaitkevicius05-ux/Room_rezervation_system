
using AutoMapper;
using MeetingRoomBooking.Data;
using MeetingRoomBooking.DTOs.Rooms;
using MeetingRoomBooking.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace MeetingRoomBooking.Tests
{
    /// <summary>
    /// Tests for room listing and filtering.
    /// </summary>
    public class RoomServiceTests
    {
        private static IMapper CreateMapper()
        {
            var configuration = new MapperConfiguration(
                cfg => cfg.AddMaps(typeof(RoomsService).Assembly),
                NullLoggerFactory.Instance);

            configuration.AssertConfigurationIsValid();

            return configuration.CreateMapper();
        }

        private static RoomsService CreateService(AppDbContext context)
        {
            return new RoomsService(context, CreateMapper());
        }

        // 13
        /// <summary>
        /// Filtering by minimum capacity returns only rooms whose capacity
        /// is greater than or equal to the requested value.
        /// </summary>
        [Fact]
        public async Task GetFilteredRooms_ShouldReturnOnlyRoomsMatchingCapacity()
        {
            // Arrange
            using var context = TestHelper.CreateContext();

            TestHelper.AddRoom(context, "Small", maxCapacity: 4);
            TestHelper.AddRoom(context, "Medium", maxCapacity: 10);
            TestHelper.AddRoom(context, "Large", maxCapacity: 20);

            var service = CreateService(context);

            // Act
            var rooms = (await service.GetRoomsAsync(
                new RoomFilterDto { MinCapacity = 10 })).ToList();

            // Assert
            Assert.Equal(2, rooms.Count);
            Assert.All(rooms, room => Assert.True(room.Capacity >= 10));
            Assert.DoesNotContain(rooms, room => room.Name == "Small");
            Assert.Contains(rooms, room => room.Name == "Medium");
            Assert.Contains(rooms, room => room.Name == "Large");
        }

        // 14
        /// <summary>
        /// Filtering by floor returns only rooms located on the specified floor.
        /// </summary>
        [Fact]
        public async Task GetFilteredRooms_ShouldReturnOnlyRoomsOnSpecifiedFloor()
        {
            // Arrange
            using var context = TestHelper.CreateContext();

            TestHelper.AddRoom(context, "Floor1-A", floor: 1);
            TestHelper.AddRoom(context, "Floor2-A", floor: 2);
            TestHelper.AddRoom(context, "Floor2-B", floor: 2);
            TestHelper.AddRoom(context, "Floor3-A", floor: 3);

            var service = CreateService(context);

            // Act
            var rooms = (await service.GetRoomsAsync(
                new RoomFilterDto { Floor = 2 })).ToList();

            // Assert
            Assert.Equal(2, rooms.Count);
            Assert.All(rooms, room => Assert.Equal(2, room.Floor));
            Assert.Contains(rooms, room => room.Name == "Floor2-A");
            Assert.Contains(rooms, room => room.Name == "Floor2-B");
        }
    }
}
