using MediLink.ViewModels;

namespace MediLink.Interfaces;

public interface INavigationService
{
    ViewModelBase? CurrentViewModel { get; }

    event Action? CurrentViewModelChanged;

    void RegisterPage(string pageName, ViewModelBase viewModel);

    void NavigateTo(string pageName);
}


