namespace MediLink.Models;

public class Patient
{
    public int Id { get; set; }

    public string PatientNumber { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public Gender Gender { get; set; } = Gender.Unknown;

    public string Phone { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string EmergencyContact { get; set; } = string.Empty;

    public string? MedicalNotes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}


