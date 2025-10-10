using System;

namespace Appointment_Booking.Exceptions
{
    public class PatientNotFoundException : Exception
    {
        public PatientNotFoundException() : base("Patient not found.") { }

        public PatientNotFoundException(string message) : base(message) { }
    }
}