using MeetingRoomBooking.DTOs.Reservations;

namespace MeetingRoomBooking.Services.Interfaces
{
    public interface IReservationsService
    {
        Task<IEnumerable<ReservationDto>> GetReservationsAsync(
            ReservationFilterDto filter);

        Task<ReservationDto?> GetReservationAsync(int id);

        Task<ReservationDto> CreateReservationAsync(
            CreateReservationDto dto);

        Task<bool> CancelReservationAsync(int id);

        Task<bool> EndReservationEarlyAsync(int id);

        Task<bool> UpdateReservationAsync(
            int id,
            UpdateReservationDto dto);

        Task<bool> DeleteReservationAsync(int id);
    }
}
