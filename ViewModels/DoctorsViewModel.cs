using System.Collections.ObjectModel;
using System.Windows.Input;
using MediLink.Commands;
using MediLink.Models;
using MediLink.Repositories;

namespace MediLink.ViewModels;

public class DoctorsViewModel : ViewModelBase
{
    private readonly DoctorRepository? _doctorRepository;
    private Doctor? _selectedDoctor;
    private string _searchText = string.Empty;

    public DoctorsViewModel()
    {
        Doctors = new ObservableCollection<Doctor>();
        LoadDoctorsCommand = new RelayCommand(async () => await LoadDoctorsAsync());
    }

    public DoctorsViewModel(DoctorRepository doctorRepository)
        : this()
    {
        _doctorRepository = doctorRepository;
    }

    public ObservableCollection<Doctor> Doctors { get; }

    public Doctor? SelectedDoctor
    {
        get => _selectedDoctor;
        set => SetProperty(ref _selectedDoctor, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public ICommand LoadDoctorsCommand { get; }

    public async Task LoadDoctorsAsync()
    {
        if (_doctorRepository == null)
        {
            return;
        }

        Doctors.Clear();
        var doctors = await _doctorRepository.GetAllAsync();

        foreach (var doctor in doctors)
        {
            Doctors.Add(doctor);
        }
    }
}


