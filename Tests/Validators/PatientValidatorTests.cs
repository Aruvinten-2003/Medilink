using MediLink.Models;
using MediLink.Validators;

namespace MediLink.Tests.Validators;

public class PatientValidatorTests
{
    [Fact]
    public void RejectsMissingPatientNumberAndFullName()
    {
        var validator = new PatientValidator();
        var patient = new Patient
        {
            DateOfBirth = new DateOnly(1990, 1, 1)
        };

        var result = validator.Validate(patient);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(Patient.PatientNumber));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(Patient.FullName));
    }
}
