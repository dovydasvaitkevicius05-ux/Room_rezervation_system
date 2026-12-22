namespace MeetingRoomBooking.Services.Exceptions
{
    public enum ReservationErrorType
    {
        BadRequest,
        NotFound,
        Conflict
    }

    public class ReservationServiceException : Exception
    {
        public string ErrorCode { get; }
        public ReservationErrorType ErrorType { get; }

        public ReservationServiceException(
            ReservationErrorType errorType,
            string errorCode,
            string message)
            : base(message)
        {
            ErrorType = errorType;
            ErrorCode = errorCode;
        }
    }
}