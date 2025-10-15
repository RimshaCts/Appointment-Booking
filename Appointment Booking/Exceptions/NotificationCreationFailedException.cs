namespace Appointment_Booking.Exceptions
{
    public class NotificationCreationFailedException : Exception
    {
        public NotificationCreationFailedException(string message) : base(message) { }
    }
}
