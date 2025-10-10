using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Appointment_Booking.Models
{
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string Name { get; set; }

        [StringLength(10)]
        public string Phone { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public PatientGender Gender { get; set; }

        [DataType(DataType.Date)]
        public DateTime Dob { get; set; }

        [MaxLength(255)]
        public string Address { get; set; }

        public enum PatientGender
        {
            Male,
            Female,
            Other
        }

        // Navigation properties (optional)
        // public ICollection<Appointment> Appointments { get; set; }
        // public ICollection<MedicalRecord> MedicalRecords { get; set; }
        // public ICollection<Rating> Ratings { get; set; }
    }
}
