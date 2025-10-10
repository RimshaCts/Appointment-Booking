using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Appointment_Booking.Models
{
    public class Location
    {
        [Key]
        public int LocationId { get; set; }

        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }
        [MaxLength(255)]
        public string ClinicName { get; set; }
        [MaxLength(255)]
        public string Address { get; set; }
        [MaxLength(255)]
        public string City { get; set; }
        [MaxLength(255)]
        public string State { get; set; }
        [StringLength(6)]
        public string Pincode { get; set; }


       // public Doctor Doctor { get; set; }
    }
}
