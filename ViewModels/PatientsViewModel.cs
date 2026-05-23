using System.Collections.ObjectModel;
using System.Windows.Input;
using MediLink.Commands;
using MediLink.Models;
using MediLink.Repositories;

namespace MediLink.ViewModels;

public class PatientsViewModel : ViewModelBase
{
    private readonly PatientRepository? _patientRepository;
    private Patient? _selectedPatient;
    private string _searchText = string.Empty;

    public PatientsViewModel()
    {
        Patients = new ObservableCollection<Patient>();
        LoadPatientsCommand = new RelayCommand(async () => await LoadPatientsAsync());
    }

    public PatientsViewModel(PatientRepository patientRepository)
        : this()
    {
        _patientRepository = patientRepository;
    }

    public ObservableCollection<Patient> Patients { get; }

    public Patient? SelectedPatient
    {
        get => _selectedPatient;
        set => SetProperty(ref _selectedPatient, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public ICommand LoadPatientsCommand { get; }

    public async Task LoadPatientsAsync()
    {
        if (_patientRepository == null)
        {
            return;
        }

        Patients.Clear();
        var patients = await _patientRepository.GetAllAsync();

        foreach (var patient in patients)
        {
            Patients.Add(patient);
        }
    }
}


