namespace Appointment_Booking.Exceptions
{
    public class DoctorUpdateException : ApplicationException
    {
        public DoctorUpdateException(int id)
            : base($"Failed to update doctor with ID {id}.") { }
    }
}
