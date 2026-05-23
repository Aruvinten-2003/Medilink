using FluentValidation;
using MediLink.Models;

namespace MediLink.Validators;

public class InvoiceValidator : AbstractValidator<Invoice>
{
    public InvoiceValidator()
    {
        RuleFor(invoice => invoice.InvoiceNumber)
            .NotEmpty()
            .MaximumLength(30);

        RuleFor(invoice => invoice.PatientId)
            .GreaterThan(0);

        RuleFor(invoice => invoice.Description)
            .NotEmpty()
            .MaximumLength(300);

        RuleFor(invoice => invoice.Amount)
            .GreaterThan(0);
    }
}


