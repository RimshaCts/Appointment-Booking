using Appointment_Booking.Models;
using Appointment_Booking.Repositories;
using Appointment_Booking.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Appointment_Booking.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;

        public AppointmentService(IAppointmentRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Appointment> GetAppointments()
        {
            var appointments = _repository.GetAllAppointments();
            if (appointments == null || !appointments.Any())
                throw new AppointmentNotFoundException();
            return appointments;
        }

        public Appointment GetAppointmentById(int appointmentId)
        {
            var appointment = _repository.GetAppointmentById(appointmentId);
            if (appointment == null)
                throw new AppointmentNotFoundException($"Appointment with ID {appointmentId} not found.");
            return appointment;
        }

        public IEnumerable<Appointment> GetAppointmentsByDoctorId(int doctorId)
        {
            var appointments = _repository.GetAppointmentsByDoctorId(doctorId);
            if (appointments == null || !appointments.Any())
                throw new AppointmentNotFoundException($"No appointments found for Doctor ID {doctorId}.");
            return appointments;
        }

        public IEnumerable<Appointment> GetAppointmentsByPatientId(int patientId)
        {
            var appointments = _repository.GetAppointmentsByPatientId(patientId);
            if (appointments == null || !appointments.Any())
                throw new AppointmentNotFoundException($"No appointments found for Patient ID {patientId}.");
            return appointments;
        }

        public Appointment BookAppointment(Appointment appointment)
        {
            return _repository.BookAppointment(appointment);
        }

        public Appointment ChangeStatusToCompleted(int appointmentId)
        {
            var appointment = _repository.ChangeStatusToCompleted(appointmentId);
            if (appointment == null)
                throw new AppointmentNotFoundException();
            return appointment;
        }

        public Appointment CancelledByDoctor(int appointmentId)
        {
            var appointment = _repository.CancelledByDoctor(appointmentId);
            if (appointment == null)
                throw new AppointmentNotFoundException();
            return appointment;
        }

        public Appointment CancelledByPatient(int appointmentId)
        {
            var appointment = _repository.CancelledByPatient(appointmentId);
            if (appointment == null)
                throw new AppointmentNotFoundException();
            return appointment;
        }
    }
}

//using Appointment_Booking.Models;
//using Appointment_Booking.Repositories;
//using Appointment_Booking.Exceptions;

//namespace Appointment_Booking.Services
//{
//    public class AppointmentService : IAppointmentService
//    {
//        private readonly IAppointmentRepository _repository;

//        public AppointmentService(IAppointmentRepository repository)
//        {
//            _repository = repository;
//        }

//        public IEnumerable<Appointment> GetAppointments()
//        {
//            return _repository.GetAppointments();
//        }

//        public Appointment GetAppointmentById(int id)
//        {
//            var appointment = _repository.GetAppointmentById(id);
//            if (appointment == null)
//                throw new AppointmentNotFoundException();

//            return appointment;
//        }

//        public Appointment BookAppointment(Appointment appointment)
//        {
//            if (!_repository.IsSlotAvailable(appointment.AvailabilityId))
//                throw new SlotUnavailableException();

//            return _repository.BookAppointment(appointment);
//        }

//        public bool UpdateAppointment(Appointment appointment)
//        {
//            var exists = _repository.GetAppointmentById(appointment.AppointmentId);
//            if (exists == null)
//                throw new AppointmentNotFoundException();

//            return _repository.UpdateAppointment(appointment);
//        }

//        public bool CancelAppointment(int id)
//        {
//            var exists = _repository.GetAppointmentById(id);
//            if (exists == null)
//                throw new AppointmentNotFoundException();

//            return _repository.CancelAppointment(id);
//        }
//    }
//}