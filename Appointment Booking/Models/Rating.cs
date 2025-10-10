using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Appointment_Booking.Models
{
    public class Rating
    {
        [Key]        
        public int RatingId { get; set; }

        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }

        [ForeignKey("Patient")]
        public int PatientId { get; set; }

        [Range(1, 5)]
        public int Value { get; set; }

        public string Feedback { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        //public required Doctor Doctor { get; set; }
        //public required Patient Patient { get; set; }
    }
}