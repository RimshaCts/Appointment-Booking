using Appointment_Booking.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Appointment_Booking.Aspects
{
    public class ExceptionHandlerAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            var exceptionType = context.Exception.GetType();
            var message = context.Exception.Message;

            if (exceptionType == typeof(AppointmentNotFoundException))
            {
                context.Result = new NotFoundObjectResult(message);
            }
            else if (exceptionType == typeof(SlotUnavailableException))
            {
                context.Result = new BadRequestObjectResult(message);
            }
            else if (exceptionType == typeof(DoctorNotFoundException))
            {
                context.Result = new NotFoundObjectResult(message);
            }
            else if (exceptionType == typeof(PatientNotFoundException))
            {
                context.Result = new NotFoundObjectResult(message);
            }
            else if (exceptionType == typeof(InvalidAppointmentStatusException))
            {
                context.Result = new BadRequestObjectResult(message);
            }
            else if (exceptionType == typeof(NotificationNotFoundException))
            {
                context.Result = new NotFoundObjectResult(message);
            }
            else if (exceptionType == typeof(NotificationAlreadyReadException))
            {
                context.Result = new BadRequestObjectResult(message);
            }
            else if (exceptionType == typeof(NotificationCreationFailedException))
            {
                context.Result = new ObjectResult(message)
                {
                    StatusCode = 500
                };
            }
            else
            {
                context.Result = new ObjectResult("An unexpected error occurred.")
                {
                    StatusCode = 500
                };
            }

            context.ExceptionHandled = true;
        }
    }
}