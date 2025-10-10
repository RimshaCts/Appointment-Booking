using System.ComponentModel.DataAnnotations;

namespace Appointment_Booking.Models
{
    public class FAQ
    {
        [Key]
        public int FaqId { get; set; }
        public string Question { get; set; }

        public string Answer { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}