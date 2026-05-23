using System.Collections.ObjectModel;
using MediLink.Models;
using MediLink.Repositories;

namespace MediLink.ViewModels;

public class DashboardViewModel : ViewModelBase
{
    private readonly PatientRepository? _patientRepository;
    private readonly DoctorRepository? _doctorRepository;
    private readonly AppointmentRepository? _appointmentRepository;
    private readonly InvoiceRepository? _invoiceRepository;
    private int _totalPatients;
    private int _totalDoctors;
    private int _todayAppointments;
    private int _unpaidInvoices;

    public DashboardViewModel()
    {
        UpcomingAppointments = new ObservableCollection<Appointment>();
    }

    public DashboardViewModel(
        PatientRepository patientRepository,
        DoctorRepository doctorRepository,
        AppointmentRepository appointmentRepository,
        InvoiceRepository invoiceRepository)
        : this()
    {
        _patientRepository = patientRepository;
        _doctorRepository = doctorRepository;
        _appointmentRepository = appointmentRepository;
        _invoiceRepository = invoiceRepository;
    }

    public int TotalPatients
    {
        get => _totalPatients;
        set => SetProperty(ref _totalPatients, value);
    }

    public int TotalDoctors
    {
        get => _totalDoctors;
        set => SetProperty(ref _totalDoctors, value);
    }

    public int TodayAppointments
    {
        get => _todayAppointments;
        set => SetProperty(ref _todayAppointments, value);
    }

    public int UnpaidInvoices
    {
        get => _unpaidInvoices;
        set => SetProperty(ref _unpaidInvoices, value);
    }

    public ObservableCollection<Appointment> UpcomingAppointments { get; }

    public async Task LoadDashboardAsync()
    {
        if (_patientRepository == null || _doctorRepository == null || _appointmentRepository == null || _invoiceRepository == null)
        {
            return;
        }

        var patients = await _patientRepository.GetAllAsync();
        var doctors = await _doctorRepository.GetAllAsync();
        var appointments = await _appointmentRepository.GetAllAsync();
        var unpaidInvoices = await _invoiceRepository.GetUnpaidAsync();

        TotalPatients = patients.Count;
        TotalDoctors = doctors.Count;
        TodayAppointments = appointments.Count(appointment => appointment.ScheduledAt.Date == DateTime.Today);
        UnpaidInvoices = unpaidInvoices.Count;

        UpcomingAppointments.Clear();
        foreach (var appointment in appointments.Where(appointment => appointment.ScheduledAt >= DateTime.Now).Take(10))
        {
            UpcomingAppointments.Add(appointment);
        }
    }
}


