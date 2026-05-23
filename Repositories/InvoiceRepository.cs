using MediLink.Data;
using MediLink.Interfaces;
using MediLink.Models;
using Microsoft.EntityFrameworkCore;

namespace MediLink.Repositories;

public class InvoiceRepository : IRepository<Invoice>
{
    private readonly MediLinkDbContext _dbContext;

    public InvoiceRepository(MediLinkDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Invoice>> GetAllAsync()
    {
        return await _dbContext.Invoices
            .Include(invoice => invoice.Patient)
            .OrderByDescending(invoice => invoice.IssueDate)
            .ToListAsync();
    }

    public async Task<Invoice?> GetByIdAsync(int id)
    {
        return await _dbContext.Invoices
            .Include(invoice => invoice.Patient)
            .FirstOrDefaultAsync(invoice => invoice.Id == id);
    }

    public async Task<List<Invoice>> GetByPatientIdAsync(int patientId)
    {
        return await _dbContext.Invoices
            .Where(invoice => invoice.PatientId == patientId)
            .OrderByDescending(invoice => invoice.IssueDate)
            .ToListAsync();
    }

    public async Task<List<Invoice>> GetUnpaidAsync()
    {
        return await _dbContext.Invoices
            .Include(invoice => invoice.Patient)
            .Where(invoice => invoice.Status == InvoiceStatus.Unpaid)
            .OrderByDescending(invoice => invoice.IssueDate)
            .ToListAsync();
    }

    public async Task AddAsync(Invoice invoice)
    {
        _dbContext.Invoices.Add(invoice);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Invoice invoice)
    {
        _dbContext.Invoices.Update(invoice);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var invoice = await _dbContext.Invoices.FindAsync(id);

        if (invoice == null)
        {
            return;
        }

        _dbContext.Invoices.Remove(invoice);
        await _dbContext.SaveChangesAsync();
    }
}


