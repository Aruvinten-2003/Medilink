using System.Windows.Input;
using MediLink.Commands;
using MediLink.Interfaces;

namespace MediLink.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;
    private ViewModelBase? _currentViewModel;

    public MainViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
        _navigationService.CurrentViewModelChanged += OnCurrentViewModelChanged;
        NavigateCommand = new RelayCommand(() => Task.CompletedTask);
    }

    public ViewModelBase? CurrentViewModel
    {
        get => _currentViewModel;
        private set => SetProperty(ref _currentViewModel, value);
    }

    public ICommand NavigateCommand { get; }

    public void NavigateTo(string pageName)
    {
        _navigationService.NavigateTo(pageName);
    }

    private void OnCurrentViewModelChanged()
    {
        CurrentViewModel = _navigationService.CurrentViewModel;
    }
}


