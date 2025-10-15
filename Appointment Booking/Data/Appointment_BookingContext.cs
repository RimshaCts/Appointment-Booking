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

        protected Appointment_BookingContext()
        {
        }

        public DbSet<Appointment> Appointment { get; set; } 
        public DbSet<Availability> Availabilities { get; set; } 
        public DbSet<Location> Location { get; set; } 
        public DbSet<Doctor> Doctors { get; set; } 
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public IEnumerable<object> Availability { get; internal set; }
        //public object Location { get; internal set; }
        public IEnumerable<object> Patient { get; internal set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    // Prevent multiple cascade paths
        //    modelBuilder.Entity<Availability>()
        //        .HasOne(a => a.Location)
        //        .WithMany()
        //        .HasForeignKey(a => a.LocationId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    modelBuilder.Entity<Appointment>()
        //        .HasOne(a => a.Availability)
        //        .WithMany()
        //        .HasForeignKey(a => a.AvailabilityId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    modelBuilder.Entity<Appointment>()
        //        .HasOne(a => a.Doctor)
        //        .WithMany()
        //        .HasForeignKey(a => a.DoctorId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    modelBuilder.Entity<Appointment>()
        //        .HasOne(a => a.Patient)
        //        .WithMany()
        //        .HasForeignKey(a => a.PatientId)
        //        .OnDelete(DeleteBehavior.Restrict);
        //}
    }
}