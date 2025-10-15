using Appointment_Booking.Data;
using Appointment_Booking.Models;
using System.Collections.Generic;
using System.Linq;

namespace Appointment_Booking.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly Appointment_BookingContext _context;

        public NotificationRepository(Appointment_BookingContext context)
        {
            _context = context;
        }

        public void AddNotification(Notification notification)
        {
            _context.Notification.Add(notification);
            _context.SaveChanges();
        }

        public IEnumerable<Notification> GetNotificationsByUserId(int userId)
        {
            return _context.Notification
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
        }

        public Notification GetNotificationById(int id)
        {
            return _context.Notification.FirstOrDefault(n => n.NotificationId == id);
        }

        public void UpdateNotification(Notification notification)
        {
            _context.Notification.Update(notification);
            _context.SaveChanges();
        }
    }
}

////using Appointment_Booking.Data;
////using Appointment_Booking.Models;

////namespace Appointment_Booking.Repositories
////{
////    public class NotificationRepository : INotificationRepository
////    {
////        private readonly Appointment_BookingContext _context;

////        public NotificationRepository(Appointment_BookingContext context)
////        {
////            _context = context;
////        }

////        public void AddNotification(Notification notification)
////        {
////            _context.Notification.Add(notification);
////            _context.SaveChanges();
////        }

////        public IEnumerable<Notification> GetNotificationsByUserId(int userId)
////        {
////            return _context.Notification.Where(n => n.UserId == userId).ToList();
//        }

////        public Notification GetNotificationById(int id)
////        {
////            return _context.Notification.FirstOrDefault(n => n.NotificationId == id);
////        }

////        public void UpdateNotification(Notification notification)
////        {
////            _context.Notification.Update(notification);
////            _context.SaveChanges();
////        }
////    }
////}