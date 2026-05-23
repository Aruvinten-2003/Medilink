using MediLink.Interfaces;
using MediLink.ViewModels;

namespace MediLink.Services;

public class NavigationService : INavigationService
{
    private readonly Dictionary<string, ViewModelBase> _pages = new(StringComparer.OrdinalIgnoreCase);

    public ViewModelBase? CurrentViewModel { get; private set; }

    public event Action? CurrentViewModelChanged;

    public void RegisterPage(string pageName, ViewModelBase viewModel)
    {
        _pages[pageName] = viewModel;
    }

    public void NavigateTo(string pageName)
    {
        if (!_pages.TryGetValue(pageName, out var viewModel))
        {
            throw new InvalidOperationException($"Page '{pageName}' is not registered.");
        }

        CurrentViewModel = viewModel;
        CurrentViewModelChanged?.Invoke();
    }
}


