using FluentValidation;
using MediLink.Models;

namespace MediLink.Validators;

public class AppointmentValidator : AbstractValidator<Appointment>
{
    public AppointmentValidator()
    {
        RuleFor(appointment => appointment.PatientId)
            .GreaterThan(0);

        RuleFor(appointment => appointment.DoctorId)
            .GreaterThan(0);

        RuleFor(appointment => appointment.ScheduledAt)
            .GreaterThan(DateTime.Now.AddMinutes(-1))
            .WithMessage("Appointment time must be now or in the future.");

        RuleFor(appointment => appointment.Reason)
            .NotEmpty()
            .MaximumLength(300);
    }
}


