using MeetingRoomBooking.DTOs.RoomUsage;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.Services.Interfaces
{
    public interface IRoomsUsageService
    {
        Task<IEnumerable<RoomUsageDto>> GetMostPopularRoomsAsync();
        Task<IEnumerable<RoomUsageDto>> GetMostCanceledRoomsAsync();
    }
}
