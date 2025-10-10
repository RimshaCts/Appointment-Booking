using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Appointment_Booking.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        //public User User { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string Name { get; set; }

        [StringLength(10)]
        public string Phone { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(100)]
        public string Specialization { get; set; }

        [Range(0,100)]
        public int ExperienceYears { get; set; }

        [Required]
        [MaxLength(200)]
        public string Qualification { get; set; }

        [Required]
        public DoctorGender Gender { get; set; }

        public enum DoctorGender
        {
            Male,
            Female,
            Other
        }

        // Navigation properties (optional)
        // public ICollection<Location> Locations { get; set; }
        // public ICollection<Availability> Availabilities { get; set; }
        // public ICollection<Appointment> Appointments { get; set; }
        // public ICollection<MedicalRecord> MedicalRecords { get; set; }
        // public ICollection<Rating> Ratings { get; set; }
    }
}