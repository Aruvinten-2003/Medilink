using MediLink.Data;
using MediLink.Models;
using Microsoft.EntityFrameworkCore;

namespace MediLink.Tests.Data;

public class MediLinkDbContextTests
{
    [Fact]
    public async Task CanSavePatientDoctorAppointmentAndInvoice()
    {
        var options = new DbContextOptionsBuilder<MediLinkDbContext>()
            .UseInMemoryDatabase($"medilink-{Guid.NewGuid()}")
            .Options;

        await using var dbContext = new MediLinkDbContext(options);

        var patient = new Patient
        {
            PatientNumber = "P-1001",
            FullName = "Test Patient",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Gender = Gender.Unknown
        };

        var doctor = new Doctor
        {
            DoctorNumber = "D-1001",
            FullName = "Dr. Test",
            Department = "General Medicine"
        };

        dbContext.Patients.Add(patient);
        dbContext.Doctors.Add(doctor);
        await dbContext.SaveChangesAsync();

        dbContext.Appointments.Add(new Appointment
        {
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            ScheduledAt = DateTime.Today.AddHours(10),
            Reason = "Consultation"
        });

        dbContext.Invoices.Add(new Invoice
        {
            InvoiceNumber = "INV-1001",
            PatientId = patient.Id,
            Description = "Consultation",
            Amount = 50m
        });

        await dbContext.SaveChangesAsync();

        Assert.Equal(1, await dbContext.Patients.CountAsync());
        Assert.Equal(1, await dbContext.Doctors.CountAsync());
        Assert.Equal(1, await dbContext.Appointments.CountAsync());
        Assert.Equal(1, await dbContext.Invoices.CountAsync());
    }
}
