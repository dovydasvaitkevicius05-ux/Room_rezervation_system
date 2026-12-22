using MeetingRoomBooking.DTOs.Rooms;

namespace MeetingRoomBooking.Services.Interfaces
{
    public interface IRoomsService
    {
        Task<IEnumerable<RoomDto>> GetRoomsAsync(RoomFilterDto filter);

        Task<RoomDto?> GetRoomAsync(int id);

        Task<RoomDto> CreateRoomAsync(CreateRoomDto dto);

        Task<bool> UpdateRoomAsync(int id, UpdateRoomDto dto);

        Task<bool> DeleteRoomAsync(int id);
    }
}