namespace MeetingRoomBooking.Models.Enums;

public enum ReservationStatus
{
    /// <summary>
    /// Planned meeting.
    /// </summary>
    Booked,

    /// <summary>
    /// Meeting finished.
    /// </summary>
    Completed,

    /// <summary>
    /// Reservation canceled.
    /// </summary>
    Cancelled
}