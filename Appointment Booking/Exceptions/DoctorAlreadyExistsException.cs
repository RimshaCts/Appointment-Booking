namespace Appointment_Booking.Exceptions
{
    public class DoctorAlreadyExistsException : ApplicationException
    {
        public DoctorAlreadyExistsException() { }
        public DoctorAlreadyExistsException(string name) : base($"Doctor Name '{name}' Already Exists") { }

    }
}
