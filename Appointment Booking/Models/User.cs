using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Appointment_Booking.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(255)]
        public string Password { get; set; }
        
        public string Image { get; set; } = "default.jpg"; // Default image

        [Required]
        public UserRole Role { get; set; }

        public enum UserRole
        {
            Doctor,
            Patient,
            Admin
        }

        // Navigation properties
        //public required Doctor Doctor { get; set; }
        //public required Patient Patient { get; set; }

        //public required ICollection<Notification> Notifications { get; set; }
    }
}
