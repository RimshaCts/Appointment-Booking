//using Appointment_Booking.Data;
//using Appointment_Booking.Models;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Threading;
//using System.Threading.Tasks;

//public class AppointmentStatusUpdaterService : BackgroundService
//{
//    private readonly ILogger<AppointmentStatusUpdaterService> _logger;
//    private readonly IServiceProvider _serviceProvider;

//    public AppointmentStatusUpdaterService(ILogger<AppointmentStatusUpdaterService> logger, IServiceProvider serviceProvider)
//    {
//        _logger = logger;
//        _serviceProvider = serviceProvider;
//    }

//    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//    {
//        _logger.LogInformation("Appointment Status Updater Service is starting.");

//        while (!stoppingToken.IsCancellationRequested)
//        {
//            _logger.LogInformation("Checking for appointments to mark as completed...");

//            await UpdateAppointmentStatuses();

//            // Wait for 1 minute before running again. Adjust this as needed.
//            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
//        }

//        _logger.LogInformation("Appointment Status Updater Service is stopping.");
//    }

//    private async Task UpdateAppointmentStatuses()
//    {
//        // We need to create a new scope to resolve scoped services like DbContext
//        using (var scope = _serviceProvider.CreateScope())
//        {
//            var context = scope.ServiceProvider.GetRequiredService<Appointment_BookingContext>();
//            var currentTime = DateTime.Now;

//            // Find all 'Booked' appointments where the end time has passed
//            // Note: This assumes you have navigation properties uncommented and configured.
//            var appointmentsToComplete = (await context.Appointment
//                .Include(a => a.Availability)
//                .Where(a => a.Status == Appointment.AppointmentStatus.Booked)
//                .ToListAsync()) // Get data from database first
//                .Where(a => a.Availability.Date.Add(a.Availability.EndTime) < currentTime);


//            if (appointmentsToComplete.Any())
//            {
//                foreach (var appointment in appointmentsToComplete)
//                {
//                    appointment.Status = Appointment.AppointmentStatus.Completed;
//                    _logger.LogInformation($"AppointmentId {appointment.AppointmentId} status changed to Completed.");
//                }

//                await context.SaveChangesAsync();
//            }
//            else
//            {
//                _logger.LogInformation("No appointments to update at this time.");
//            }
//        }
//    }
//}