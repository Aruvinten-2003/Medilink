using FluentValidation;
using MediLink.Models;

namespace MediLink.Validators;

public class DoctorValidator : AbstractValidator<Doctor>
{
    public DoctorValidator()
    {
        RuleFor(doctor => doctor.DoctorNumber)
            .NotEmpty()
            .MaximumLength(30);

        RuleFor(doctor => doctor.FullName)
            .NotEmpty()
            .MaximumLength(160);

        RuleFor(doctor => doctor.Department)
            .NotEmpty()
            .MaximumLength(120);

        RuleFor(doctor => doctor.Specialization).MaximumLength(120);
        RuleFor(doctor => doctor.Phone).MaximumLength(40);
        RuleFor(doctor => doctor.Email).EmailAddress().When(doctor => !string.IsNullOrWhiteSpace(doctor.Email));
        RuleFor(doctor => doctor.AvailabilityNotes).MaximumLength(1000);
    }
}


