using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Appointment_Booking.Models
{
    public class Availability
    {
        [Key]
        public int AvailabilityId { get; set; }

        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }
        //public Doctor Doctor { get; set; }

        [ForeignKey("Location")]
        public int LocationId { get; set; }
        //public Location Location { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }   //work on these

        [Required]
        public TimeSpan EndTime { get; set; }

        [Required]
        public AvailabilityStatus Status { get; set; }

        public enum AvailabilityStatus
        {
            Available,
            Unavailable
        }

        // Navigation property
        //public required ICollection<Appointment> Appointments { get; set; }
    }
}