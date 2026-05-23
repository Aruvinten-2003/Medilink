using MediLink.Data;
using MediLink.Interfaces;
using MediLink.Models;
using Microsoft.EntityFrameworkCore;

namespace MediLink.Repositories;

public class DoctorRepository : IRepository<Doctor>
{
    private readonly MediLinkDbContext _dbContext;

    public DoctorRepository(MediLinkDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Doctor>> GetAllAsync()
    {
        return await _dbContext.Doctors
            .Include(doctor => doctor.Appointments)
            .OrderBy(doctor => doctor.FullName)
            .ToListAsync();
    }

    public async Task<Doctor?> GetByIdAsync(int id)
    {
        return await _dbContext.Doctors
            .Include(doctor => doctor.Appointments)
            .FirstOrDefaultAsync(doctor => doctor.Id == id);
    }

    public async Task AddAsync(Doctor doctor)
    {
        _dbContext.Doctors.Add(doctor);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Doctor doctor)
    {
        _dbContext.Doctors.Update(doctor);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var doctor = await _dbContext.Doctors.FindAsync(id);

        if (doctor == null)
        {
            return;
        }

        _dbContext.Doctors.Remove(doctor);
        await _dbContext.SaveChangesAsync();
    }
}


