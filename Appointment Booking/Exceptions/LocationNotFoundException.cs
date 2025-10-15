namespace Appointment_Booking.Exceptions
{
    public class LocationNotFoundException : Exception
    {
        public LocationNotFoundException(int locationId)
            : base($"Location with ID {locationId} not found.") { }
    }
}
