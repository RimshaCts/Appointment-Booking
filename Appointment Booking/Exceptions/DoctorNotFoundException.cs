using System;

namespace Appointment_Booking.Exceptions
{
    public class DoctorNotFoundException : ApplicationException
    {
        public DoctorNotFoundException() : base("Doctor not found.") { }

        public DoctorNotFoundException(string message) : base(message) { }

        public DoctorNotFoundException(int id)
            : base($"Doctor with ID {id} was not found.") { }
    }
}