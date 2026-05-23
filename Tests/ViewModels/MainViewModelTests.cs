using MediLink.Services;
using MediLink.ViewModels;

namespace MediLink.Tests.ViewModels;

public class MainViewModelTests
{
    [Fact]
    public void NavigationServiceChangesCurrentViewModel()
    {
        var navigationService = new NavigationService();
        var dashboard = new DashboardViewModel();

        navigationService.RegisterPage("Dashboard", dashboard);
        navigationService.NavigateTo("Dashboard");

        Assert.Same(dashboard, navigationService.CurrentViewModel);
    }
}
