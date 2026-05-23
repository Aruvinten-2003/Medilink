using MediLink.Data;
using MediLink.Interfaces;
using MediLink.Models;
using Microsoft.EntityFrameworkCore;

namespace MediLink.Repositories;

public class AppointmentRepository : IRepository<Appointment>
{
    private readonly MediLinkDbContext _dbContext;

    public AppointmentRepository(MediLinkDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Appointment>> GetAllAsync()
    {
        return await _dbContext.Appointments
            .Include(appointment => appointment.Patient)
            .Include(appointment => appointment.Doctor)
            .OrderBy(appointment => appointment.ScheduledAt)
            .ToListAsync();
    }

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _dbContext.Appointments
            .Include(appointment => appointment.Patient)
            .Include(appointment => appointment.Doctor)
            .FirstOrDefaultAsync(appointment => appointment.Id == id);
    }

    public async Task<List<Appointment>> GetByPatientIdAsync(int patientId)
    {
        return await _dbContext.Appointments
            .Include(appointment => appointment.Doctor)
            .Where(appointment => appointment.PatientId == patientId)
            .OrderBy(appointment => appointment.ScheduledAt)
            .ToListAsync();
    }

    public async Task<List<Appointment>> GetByDoctorIdAsync(int doctorId)
    {
        return await _dbContext.Appointments
            .Include(appointment => appointment.Patient)
            .Where(appointment => appointment.DoctorId == doctorId)
            .OrderBy(appointment => appointment.ScheduledAt)
            .ToListAsync();
    }

    public async Task AddAsync(Appointment appointment)
    {
        _dbContext.Appointments.Add(appointment);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Appointment appointment)
    {
        _dbContext.Appointments.Update(appointment);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var appointment = await _dbContext.Appointments.FindAsync(id);

        if (appointment == null)
        {
            return;
        }

        _dbContext.Appointments.Remove(appointment);
        await _dbContext.SaveChangesAsync();
    }
}


