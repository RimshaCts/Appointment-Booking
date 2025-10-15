using Microsoft.EntityFrameworkCore;
using Appointment_Booking.Models;

namespace Appointment_Booking.Data
{
    public class Appointment_BookingContext : DbContext
    {
        public Appointment_BookingContext(DbContextOptions<Appointment_BookingContext> options)
            : base(options)
        {
        }

        protected Appointment_BookingContext() { }

        public DbSet<Appointment> Appointment { get; set; }
        public DbSet<Availability> Availabilities { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Notification> Notification { get; set; }
        public DbSet<User> Users { get; set; } // Add if not already present
    }
}

//using Microsoft.EntityFrameworkCore;
//using Appointment_Booking.Models;

//namespace Appointment_Booking.Data
//{
//    public class Appointment_BookingContext : DbContext
//    {
//        public Appointment_BookingContext(DbContextOptions<Appointment_BookingContext> options)
//            : base(options)
//        {
//        }

//        protected Appointment_BookingContext()
//        {
//        }

//        public DbSet<Appointment> Appointment { get; set; } 
//        public DbSet<Availability> Availabilities { get; set; } 
//        public DbSet<Location> Locations { get; set; } 
//        public DbSet<Doctor> Doctors { get; set; } 
//        public DbSet<Patient> Patients { get; set; }
//        public IEnumerable<object> Availability { get; internal set; }
//        public object Location { get; internal set; }
//        public IEnumerable<object> Patient { get; internal set; }
//        public DbSet<Appointment_Booking.Models.Notification> Notification { get; set; } = default!;


//    }
//}