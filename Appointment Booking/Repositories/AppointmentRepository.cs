using Appointment_Booking.Data;
using Appointment_Booking.Exceptions;
using Appointment_Booking.Models;
using System.Collections.Generic;
using System.Linq;

namespace Appointment_Booking.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly Appointment_BookingContext _context;

        public AppointmentRepository(Appointment_BookingContext context)
        {
            _context = context;
        }

        public IEnumerable<Appointment> GetAllAppointments()
        {
            return _context.Appointment.ToList();
        }

        public Appointment GetAppointmentById(int appointmentId)
        {
            return _context.Appointment.FirstOrDefault(a => a.AppointmentId == appointmentId);
        }

        public IEnumerable<Appointment> GetAppointmentsByDoctorId(int doctorId)
        {
            return _context.Appointment.Where(a => a.DoctorId == doctorId).ToList();
        }

        public IEnumerable<Appointment> GetAppointmentsByPatientId(int patientId)
        {
            return _context.Appointment.Where(a => a.PatientId == patientId).ToList();
        }

        public Appointment BookAppointment(Appointment appointment)
        {
            // Find the availability slot for the appointment
            var availability = _context.Availabilities.FirstOrDefault(a => a.AvailabilityId == appointment.AvailabilityId);

            // Check if the slot exists and is available
            if (availability == null || availability.Status == Availability.AvailabilityStatus.Unavailable)
            {
               
                throw new SlotUnavailableException();
            }

            // Change the availability status to Unavailable
            availability.Status = Availability.AvailabilityStatus.Unavailable;
            _context.Availabilities.Update(availability);

            // Add the new appointment
            _context.Appointment.Add(appointment);

            // Save both changes (availability update and new appointment) in a single transaction
            _context.SaveChanges();
            return appointment;
        }
        //public Appointment BookAppointment(Appointment appointment)
        //{
        //    _context.Appointment.Add(appointment);
        //    _context.SaveChanges();
        //    return appointment;
        //}

        public Appointment ChangeStatusToCompleted(int appointmentId)
        {
            var appointment = GetAppointmentById(appointmentId);
            if (appointment != null && appointment.Status == Appointment.AppointmentStatus.Booked)
            {
                appointment.Status = Appointment.AppointmentStatus.Completed;
                _context.SaveChanges();
            }
            return appointment;
        }

        public Appointment CancelledByDoctor(int appointmentId)
        {
            var appointment = GetAppointmentById(appointmentId);
            if (appointment != null && appointment.Status == Appointment.AppointmentStatus.Booked)
            {
                appointment.Status = Appointment.AppointmentStatus.CancelledByDoctor;
                _context.SaveChanges();
            }
            return appointment;
        }

        public Appointment CancelledByPatient(int appointmentId)
        {
            var appointment = GetAppointmentById(appointmentId);
            if (appointment != null && appointment.Status == Appointment.AppointmentStatus.Booked)
            {
                appointment.Status = Appointment.AppointmentStatus.CancelledByPatient;
                _context.SaveChanges();
            }
            return appointment;
        }

      
    }
}



//using Appointment_Booking.Data;
//using Appointment_Booking.Models;
//using Microsoft.EntityFrameworkCore;

//namespace Appointment_Booking.Repositories
//{
//    public class AppointmentRepository : IAppointmentRepository
//    {
//        private readonly Appointment_BookingContext _context;

//        public AppointmentRepository(Appointment_BookingContext context)
//        {
//            _context = context;
//        }

//        public IEnumerable<Appointment> GetAppointments()
//        {
//            return _context.Appointment.ToList();
//        }

//        public Appointment GetAppointmentById(int id)
//        {
//            return _context.Appointment.Find(id);
//        }

//        public bool IsSlotAvailable(int availabilityId)
//        {
//            var slot = _context.Availabilities.FirstOrDefault(a =>
//                a.AvailabilityId == availabilityId &&
//                a.Status == Availability.AvailabilityStatus.Available);

//            return slot != null;
//        }

//        public Appointment BookAppointment(Appointment appointment)
//        {
//            appointment.Status = Appointment.AppointmentStatus.Booked;
//            appointment.CreatedAt = DateTime.Now;

//            _context.Appointment.Add(appointment);

//            var slot = _context.Availabilities.Find(appointment.AvailabilityId);
//            if (slot != null)
//            {
//                slot.Status = Availability.AvailabilityStatus.Unavailable;
//                _context.Availabilities.Update(slot);
//            }

//            _context.SaveChanges();
//            return appointment;
//        }

//        public bool UpdateAppointment(Appointment appointment)
//        {
//            var existing = _context.Appointment.Find(appointment.AppointmentId);
//            if (existing == null) return false;

//            _context.Entry(existing).CurrentValues.SetValues(appointment);
//            _context.SaveChanges();
//            return true;
//        }

//        public bool CancelAppointment(int id)
//        {
//            var appointment = _context.Appointment.Find(id);
//            if (appointment == null) return false;

//            appointment.Status = Appointment.AppointmentStatus.CancelledByPatient;
//            _context.Appointment.Update(appointment);
//            _context.SaveChanges();
//            return true;
//        }
//    }
//}