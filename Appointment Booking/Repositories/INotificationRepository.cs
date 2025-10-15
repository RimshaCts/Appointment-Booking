using Appointment_Booking.Models;
using System.Collections.Generic;

namespace Appointment_Booking.Repositories
{
    public interface INotificationRepository
    {
        void AddNotification(Notification notification);
        IEnumerable<Notification> GetNotificationsByUserId(int userId);
        Notification GetNotificationById(int id);
        void UpdateNotification(Notification notification);
    }
}





//using Appointment_Booking.Models;

//namespace Appointment_Booking.Repositories
//{
//    public interface INotificationRepository
//    {
//        void AddNotification(Notification notification);
//        IEnumerable<Notification> GetNotificationsByUserId(int userId);
//        Notification GetNotificationById(int id);
//        void UpdateNotification(Notification notification);
//    }
//}