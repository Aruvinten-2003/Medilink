using MediLink.Data;
using MediLink.Interfaces;
using MediLink.Models;
using Microsoft.EntityFrameworkCore;

namespace MediLink.Repositories;

public class PatientRepository : IRepository<Patient>
{
    private readonly MediLinkDbContext _dbContext;

    public PatientRepository(MediLinkDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Patient>> GetAllAsync()
    {
        return await _dbContext.Patients
            .Include(patient => patient.Appointments)
            .Include(patient => patient.Invoices)
            .OrderBy(patient => patient.FullName)
            .ToListAsync();
    }

    public async Task<Patient?> GetByIdAsync(int id)
    {
        return await _dbContext.Patients
            .Include(patient => patient.Appointments)
            .Include(patient => patient.Invoices)
            .FirstOrDefaultAsync(patient => patient.Id == id);
    }

    public async Task AddAsync(Patient patient)
    {
        _dbContext.Patients.Add(patient);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Patient patient)
    {
        _dbContext.Patients.Update(patient);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var patient = await _dbContext.Patients.FindAsync(id);

        if (patient == null)
        {
            return;
        }

        _dbContext.Patients.Remove(patient);
        await _dbContext.SaveChangesAsync();
    }
}

