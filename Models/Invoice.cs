namespace MediLink.Models;

public class Invoice
{
    public int Id { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    public int PatientId { get; set; }

    public Patient? Patient { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public InvoiceStatus Status { get; set; } = InvoiceStatus.Unpaid;

    public DateOnly IssueDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public DateOnly? PaidDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}


