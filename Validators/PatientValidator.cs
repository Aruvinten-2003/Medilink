using FluentValidation;
using MediLink.Models;

namespace MediLink.Validators;

public class PatientValidator : AbstractValidator<Patient>
{
    public PatientValidator()
    {
        RuleFor(patient => patient.PatientNumber)
            .NotEmpty()
            .MaximumLength(30);

        RuleFor(patient => patient.FullName)
            .NotEmpty()
            .MaximumLength(160);

        RuleFor(patient => patient.DateOfBirth)
            .Must(date => date != default && date <= DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Date of birth cannot be in the future.");

        RuleFor(patient => patient.Phone).MaximumLength(40);
        RuleFor(patient => patient.Address).MaximumLength(300);
        RuleFor(patient => patient.EmergencyContact).MaximumLength(160);
        RuleFor(patient => patient.MedicalNotes).MaximumLength(1000);
    }
}


