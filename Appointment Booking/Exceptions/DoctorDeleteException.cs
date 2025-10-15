namespace Appointment_Booking.Exceptions
{
    public class DoctorDeletionException : ApplicationException
    {
        public DoctorDeletionException(int id)
            : base($"Failed to delete doctor with ID {id}.") { }
    }
}
