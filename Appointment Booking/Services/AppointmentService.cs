using Appointment_Booking.Models;
using Appointment_Booking.Repositories;
using Appointment_Booking.Exceptions;
using Appointment_Booking.Services;
using System.Collections.Generic;
using System.Linq;

namespace Appointment_Booking.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;
        private readonly INotificationService _notificationService;

        public AppointmentService(IAppointmentRepository repository, INotificationService notificationService)
        {
            _repository = repository;
            _notificationService = notificationService;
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
            var booked = _repository.BookAppointment(appointment);
            _notificationService.CreateNotificationOnAppointmentBooked(booked.AppointmentId);
            return booked;
        }

        public Appointment ChangeStatusToCompleted(int appointmentId)
        {
            var appointment = _repository.ChangeStatusToCompleted(appointmentId);
            if (appointment == null)
                throw new AppointmentNotFoundException();

            // Notification excluded as per your current scope
            return appointment;
        }



        

        public Appointment CancelledByDoctor(int appointmentId)
        {
            var appointment = _repository.CancelledByDoctor(appointmentId);
            if (appointment == null)
                throw new AppointmentNotFoundException();
            if (appointment.Status != Appointment.AppointmentStatus.Booked)
            {
                throw new InvalidAppointmentStatusException("Only a 'Booked' appointment can be marked as completed.");
            }

            _notificationService.CreateNotificationOnAppointmentCancelledByDoctor(appointment.AppointmentId);
            return appointment;
        }

        public Appointment CancelledByPatient(int appointmentId)
        {
            var appointment = _repository.CancelledByPatient(appointmentId);
            if (appointment == null)
                throw new AppointmentNotFoundException();
            if (appointment.Status != Appointment.AppointmentStatus.Booked)
            {
                throw new InvalidAppointmentStatusException("Only a 'Booked' appointment can be marked as completed.");
            }

            _notificationService.CreateNotificationOnAppointmentCancelledByPatient(appointment.AppointmentId);
            return appointment;
        }
    }
}


//using Appointment_Booking.Models;
//using Appointment_Booking.Repositories;
//using Appointment_Booking.Exceptions;
//using Appointment_Booking.Services;
//using System.Collections.Generic;
//using System.Linq;

//namespace Appointment_Booking.Services
//{
//    public class AppointmentService : IAppointmentService
//    {
//        private readonly IAppointmentRepository _repository;
//        private readonly INotificationService _notificationService;

//        public AppointmentService(IAppointmentRepository repository, INotificationService notificationService)
//        {
//            _repository = repository;
//            _notificationService = notificationService;
//        }

//        public IEnumerable<Appointment> GetAppointments()
//        {
//            var appointments = _repository.GetAllAppointments();
//            if (appointments == null || !appointments.Any())
//                throw new AppointmentNotFoundException();
//            return appointments;
//        }

//        public Appointment GetAppointmentById(int appointmentId)
//        {
//            var appointment = _repository.GetAppointmentById(appointmentId);
//            if (appointment == null)
//                throw new AppointmentNotFoundException($"Appointment with ID {appointmentId} not found.");
//            return appointment;
//        }

//        public IEnumerable<Appointment> GetAppointmentsByDoctorId(int doctorId)
//        {
//            var appointments = _repository.GetAppointmentsByDoctorId(doctorId);
//            if (appointments == null || !appointments.Any())
//                throw new AppointmentNotFoundException($"No appointments found for Doctor ID {doctorId}.");
//            return appointments;
//        }

//        public IEnumerable<Appointment> GetAppointmentsByPatientId(int patientId)
//        {
//            var appointments = _repository.GetAppointmentsByPatientId(patientId);
//            if (appointments == null || !appointments.Any())
//                throw new AppointmentNotFoundException($"No appointments found for Patient ID {patientId}.");
//            return appointments;
//        }

//        public Appointment BookAppointment(Appointment appointment)
//        {
//            var booked = _repository.BookAppointment(appointment);
//            _notificationService.CreateNotificationOnAppointmentBooked(booked, "Doctor");
//            return booked;
//        }

//        public Appointment ChangeStatusToCompleted(int appointmentId)
//        {
//            var appointment = _repository.ChangeStatusToCompleted(appointmentId);
//            if (appointment == null)
//                throw new AppointmentNotFoundException();

//            _notificationService.CreateNotificationOnAppointmentCompleted(appointment, "Doctor");
//            return appointment;
//        }

//        public Appointment CancelledByDoctor(int appointmentId)
//        {
//            var appointment = _repository.CancelledByDoctor(appointmentId);
//            if (appointment == null)
//                throw new AppointmentNotFoundException();

//            _notificationService.CreateNotificationOnAppointmentCancelledByDoctor(appointment, "Doctor", "Patient");
//            return appointment;
//        }

//        public Appointment CancelledByPatient(int appointmentId)
//        {
//            var appointment = _repository.CancelledByPatient(appointmentId);
//            if (appointment == null)
//                throw new AppointmentNotFoundException();

//            _notificationService.CreateNotificationOnAppointmentCancelledByPatient(appointment, "Doctor", "Patient");
//            return appointment;
//        }
//    }
//}




//using Appointment_Booking.Models;
//using Appointment_Booking.Repositories;
//using Appointment_Booking.Exceptions;
//using Appointment_Booking.Services;
//using System.Collections.Generic;
//using System.Linq;

//namespace Appointment_Booking.Services
//{
//    public class AppointmentService : IAppointmentService
//    {
//        private readonly IAppointmentRepository _repository;
//        private readonly INotificationService _notificationService;

//        public AppointmentService(IAppointmentRepository repository, INotificationService notificationService)
//        {
//            _repository = repository;
//            _notificationService = notificationService;
//        }

//        public IEnumerable<Appointment> GetAppointments()
//        {
//            var appointments = _repository.GetAllAppointments();
//            if (appointments == null || !appointments.Any())
//                throw new AppointmentNotFoundException();
//            return appointments;
//        }

//        public Appointment GetAppointmentById(int appointmentId)
//        {
//            var appointment = _repository.GetAppointmentById(appointmentId);
//            if (appointment == null)
//                throw new AppointmentNotFoundException($"Appointment with ID {appointmentId} not found.");
//            return appointment;
//        }

//        public IEnumerable<Appointment> GetAppointmentsByDoctorId(int doctorId)
//        {
//            var appointments = _repository.GetAppointmentsByDoctorId(doctorId);
//            if (appointments == null || !appointments.Any())
//                throw new AppointmentNotFoundException($"No appointments found for Doctor ID {doctorId}.");
//            return appointments;
//        }

//        public IEnumerable<Appointment> GetAppointmentsByPatientId(int patientId)
//        {
//            var appointments = _repository.GetAppointmentsByPatientId(patientId);
//            if (appointments == null || !appointments.Any())
//                throw new AppointmentNotFoundException($"No appointments found for Patient ID {patientId}.");
//            return appointments;
//        }

//        public Appointment BookAppointment(Appointment appointment)
//        {
//            var booked = _repository.BookAppointment(appointment);
//            _notificationService.SendNotification(booked.PatientId, "Your appointment has been booked.");
//            return booked;
//        }

//        public Appointment ChangeStatusToCompleted(int appointmentId)
//        {
//            var appointment = _repository.ChangeStatusToCompleted(appointmentId);
//            if (appointment == null)
//                throw new AppointmentNotFoundException();

//            _notificationService.SendNotification(appointment.PatientId, "Your appointment has been marked as completed.");
//            _notificationService.SendNotification(appointment.DoctorId, "You have completed an appointment.");

//            return appointment;
//        }

//        public Appointment CancelledByDoctor(int appointmentId)
//        {
//            var appointment = _repository.CancelledByDoctor(appointmentId);
//            if (appointment == null)
//                throw new AppointmentNotFoundException();

//            _notificationService.SendNotification(appointment.PatientId, "Your appointment was cancelled by the doctor.");

//            return appointment;
//        }

//        public Appointment CancelledByPatient(int appointmentId)
//        {
//            var appointment = _repository.CancelledByPatient(appointmentId);
//            if (appointment == null)
//                throw new AppointmentNotFoundException();

//            _notificationService.SendNotification(appointment.DoctorId, "An appointment was cancelled by the patient.");

//            return appointment;
//        }
//    }
//}

//using Appointment_Booking.Models;
//using Appointment_Booking.Repositories;
//using Appointment_Booking.Exceptions;
//using System.Collections.Generic;
//using System.Linq;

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
//            var appointments = _repository.GetAllAppointments();
//            if (appointments == null || !appointments.Any())
//                throw new AppointmentNotFoundException();
//            return appointments;
//        }

//        public Appointment GetAppointmentById(int appointmentId)
//        {
//            var appointment = _repository.GetAppointmentById(appointmentId);
//            if (appointment == null)
//                throw new AppointmentNotFoundException($"Appointment with ID {appointmentId} not found.");
//            return appointment;
//        }

//        public IEnumerable<Appointment> GetAppointmentsByDoctorId(int doctorId)
//        {
//            var appointments = _repository.GetAppointmentsByDoctorId(doctorId);
//            if (appointments == null || !appointments.Any())
//                throw new AppointmentNotFoundException($"No appointments found for Doctor ID {doctorId}.");
//            return appointments;
//        }

//        public IEnumerable<Appointment> GetAppointmentsByPatientId(int patientId)
//        {
//            var appointments = _repository.GetAppointmentsByPatientId(patientId);
//            if (appointments == null || !appointments.Any())
//                throw new AppointmentNotFoundException($"No appointments found for Patient ID {patientId}.");
//            return appointments;
//        }

//        public Appointment BookAppointment(Appointment appointment)
//        {
//            return _repository.BookAppointment(appointment);
//        }

//        public Appointment ChangeStatusToCompleted(int appointmentId)
//        {
//            var appointment = _repository.ChangeStatusToCompleted(appointmentId);
//            if (appointment == null)
//                throw new AppointmentNotFoundException();
//            return appointment;
//        }

//        public Appointment CancelledByDoctor(int appointmentId)
//        {
//            var appointment = _repository.CancelledByDoctor(appointmentId);
//            if (appointment == null)
//                throw new AppointmentNotFoundException();
//            return appointment;
//        }

//        public Appointment CancelledByPatient(int appointmentId)
//        {
//            var appointment = _repository.CancelledByPatient(appointmentId);
//            if (appointment == null)
//                throw new AppointmentNotFoundException();
//            return appointment;
//        }
//    }
//}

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