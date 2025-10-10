using Appointment_Booking.Models;
using System.Collections.Generic;

namespace Appointment_Booking.Repositories
{
    public interface IAppointmentRepository
    {
        IEnumerable<Appointment> GetAllAppointments();
        Appointment GetAppointmentById(int appointmentId);
        IEnumerable<Appointment> GetAppointmentsByDoctorId(int doctorId);
        IEnumerable<Appointment> GetAppointmentsByPatientId(int patientId);
        Appointment BookAppointment(Appointment appointment);
        Appointment ChangeStatusToCompleted(int appointmentId);
        Appointment CancelledByDoctor(int appointmentId);
        Appointment CancelledByPatient(int appointmentId);
    }
}



//using Appointment_Booking.Models;

//namespace Appointment_Booking.Repositories
//{
//    public interface IAppointmentRepository
//    {
//        IEnumerable<Appointment> GetAppointments();
//        Appointment GetAppointmentById(int id);
//        Appointment BookAppointment(Appointment appointment);
//        bool UpdateAppointment(Appointment appointment);
//        bool CancelAppointment(int id);
//        bool IsSlotAvailable(int availabilityId);
//    }
//}