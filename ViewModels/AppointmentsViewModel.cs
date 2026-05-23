using System.Collections.ObjectModel;
using System.Windows.Input;
using MediLink.Commands;
using MediLink.Models;
using MediLink.Repositories;

namespace MediLink.ViewModels;

public class AppointmentsViewModel : ViewModelBase
{
    private readonly AppointmentRepository? _appointmentRepository;
    private Appointment? _selectedAppointment;
    private int _patientId;
    private int _doctorId;
    private DateTime _scheduledAt = DateTime.Now;
    private string _reason = string.Empty;
    private AppointmentStatus _status = AppointmentStatus.Scheduled;

    public AppointmentsViewModel()
    {
        Appointments = new ObservableCollection<Appointment>();
        LoadAppointmentsCommand = new RelayCommand(async () => await LoadAppointmentsAsync());
        AddAppointmentCommand = new RelayCommand(async () => await AddAppointmentAsync());
        UpdateAppointmentCommand = new RelayCommand(async () => await UpdateAppointmentAsync());
        DeleteAppointmentCommand = new RelayCommand(async () => await DeleteAppointmentAsync());
    }

    public AppointmentsViewModel(AppointmentRepository appointmentRepository)
        : this()
    {
        _appointmentRepository = appointmentRepository;
    }

    public ObservableCollection<Appointment> Appointments { get; }

    public Appointment? SelectedAppointment
    {
        get => _selectedAppointment;
        set
        {
            if (SetProperty(ref _selectedAppointment, value) && value != null)
            {
                PatientId = value.PatientId;
                DoctorId = value.DoctorId;
                ScheduledAt = value.ScheduledAt;
                Reason = value.Reason;
                Status = value.Status;
            }
        }
    }

    public int PatientId
    {
        get => _patientId;
        set => SetProperty(ref _patientId, value);
    }

    public int DoctorId
    {
        get => _doctorId;
        set => SetProperty(ref _doctorId, value);
    }

    public DateTime ScheduledAt
    {
        get => _scheduledAt;
        set => SetProperty(ref _scheduledAt, value);
    }

    public string Reason
    {
        get => _reason;
        set => SetProperty(ref _reason, value);
    }

    public AppointmentStatus Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public ICommand LoadAppointmentsCommand { get; }

    public ICommand AddAppointmentCommand { get; }

    public ICommand UpdateAppointmentCommand { get; }

    public ICommand DeleteAppointmentCommand { get; }

    public async Task LoadAppointmentsAsync()
    {
        if (_appointmentRepository == null)
        {
            return;
        }

        Appointments.Clear();
        var appointments = await _appointmentRepository.GetAllAsync();

        foreach (var appointment in appointments)
        {
            Appointments.Add(appointment);
        }
    }

    private async Task AddAppointmentAsync()
    {
        if (_appointmentRepository == null)
        {
            return;
        }

        var appointment = new Appointment
        {
            PatientId = PatientId,
            DoctorId = DoctorId,
            ScheduledAt = ScheduledAt,
            Reason = Reason,
            Status = Status,
            CreatedAt = DateTime.Now
        };

        await _appointmentRepository.AddAsync(appointment);
        await LoadAppointmentsAsync();
        ClearForm();
    }

    private async Task UpdateAppointmentAsync()
    {
        if (_appointmentRepository == null || SelectedAppointment == null)
        {
            return;
        }

        SelectedAppointment.PatientId = PatientId;
        SelectedAppointment.DoctorId = DoctorId;
        SelectedAppointment.ScheduledAt = ScheduledAt;
        SelectedAppointment.Reason = Reason;
        SelectedAppointment.Status = Status;

        await _appointmentRepository.UpdateAsync(SelectedAppointment);
        await LoadAppointmentsAsync();
        ClearForm();
    }

    private async Task DeleteAppointmentAsync()
    {
        if (_appointmentRepository == null || SelectedAppointment == null)
        {
            return;
        }

        await _appointmentRepository.DeleteAsync(SelectedAppointment.Id);
        await LoadAppointmentsAsync();
        ClearForm();
    }

    private void ClearForm()
    {
        SelectedAppointment = null;
        PatientId = 0;
        DoctorId = 0;
        ScheduledAt = DateTime.Now;
        Reason = string.Empty;
        Status = AppointmentStatus.Scheduled;
    }
}


