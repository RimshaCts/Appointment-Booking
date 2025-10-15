using Appointment_Booking.Models;

public interface INotificationService
{
    IEnumerable<Notification> GetUserNotifications(int userId);
    void MarkAsRead(int notificationId);

    void CreateNotificationOnAppointmentBooked(int appointmentId);
    void CreateNotificationOnAppointmentCancelledByDoctor(int appointmentId);
    void CreateNotificationOnAppointmentCancelledByPatient(int appointmentId);
}
