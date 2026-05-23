using MediLink.Data;
using MediLink.Models;
using Microsoft.EntityFrameworkCore;

namespace MediLink.Services;

public class BillingService
{
    private readonly MediLinkDbContext _dbContext;

    public BillingService(MediLinkDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Invoice> CreateInvoiceAsync(int patientId, string description, decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Invoice amount must be greater than zero.", nameof(amount));
        }

        var patientExists = await _dbContext.Patients.AnyAsync(patient => patient.Id == patientId);

        if (!patientExists)
        {
            throw new InvalidOperationException("Patient not found.");
        }

        var invoice = new Invoice
        {
            InvoiceNumber = GenerateInvoiceNumber(),
            PatientId = patientId,
            Description = description,
            Amount = amount,
            Status = InvoiceStatus.Unpaid,
            IssueDate = DateOnly.FromDateTime(DateTime.Today),
            CreatedAt = DateTime.Now
        };

        _dbContext.Invoices.Add(invoice);
        await _dbContext.SaveChangesAsync();

        return invoice;
    }

    public async Task MarkAsPaidAsync(int invoiceId)
    {
        var invoice = await _dbContext.Invoices.FindAsync(invoiceId);

        if (invoice == null)
        {
            throw new InvalidOperationException("Invoice not found.");
        }

        invoice.Status = InvoiceStatus.Paid;
        invoice.PaidDate = DateOnly.FromDateTime(DateTime.Today);
        await _dbContext.SaveChangesAsync();
    }

    public async Task CancelInvoiceAsync(int invoiceId)
    {
        var invoice = await _dbContext.Invoices.FindAsync(invoiceId);

        if (invoice == null)
        {
            throw new InvalidOperationException("Invoice not found.");
        }

        invoice.Status = InvoiceStatus.Cancelled;
        await _dbContext.SaveChangesAsync();
    }

    public async Task<decimal> GetTotalUnpaidAmountAsync()
    {
        return await _dbContext.Invoices
            .Where(invoice => invoice.Status == InvoiceStatus.Unpaid)
            .SumAsync(invoice => invoice.Amount);
    }

    private static string GenerateInvoiceNumber()
    {
        return $"INV-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..25].ToUpperInvariant();
    }
}


