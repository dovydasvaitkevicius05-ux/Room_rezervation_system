namespace MeetingRoomBooking.Services.Constants
{
    public class ReservationErrorCodes
    {
        public const string InvalidDateRange = "INVALID_DATE_RANGE";
        public const string InvalidStatus = "INVALID_STATUS";
        public const string ReservationNotInProgress = "RESERVATION_NOT_IN_PROGRESS";
        public const string InvalidStartTime = "INVALID_START_TIME";
        public const string InvalidEndTime = "INVALID_END_TIME";
        public const string MaxDurationExceeded = "MAX_DURATION_EXCEEDED";
        public const string BookingHorizonExceeded = "BOOKING_HORIZON_EXCEEDED";
        public const string RoomNotFound = "ROOM_NOT_FOUND";
        public const string UserNotFound = "USER_NOT_FOUND";
        public const string RoomInactive = "ROOM_INACTIVE";
        public const string RoomCapacityExceeded = "ROOM_CAPACITY_EXCEEDED";
        public const string RoomBookingConflict = "ROOM_BOOKING_CONFLICT";
        public const string OrganizerBookingConflict = "ORGANIZER_BOOKING_CONFLICT";
    }
}
