using System.Windows.Input;
using MediLink.Commands;
using MediLink.Services;

namespace MediLink.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private readonly AuthenticationService? _authenticationService;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public LoginViewModel()
    {
        LoginCommand = new RelayCommand(LoginAsync);
    }

    public LoginViewModel(AuthenticationService authenticationService)
        : this()
    {
        _authenticationService = authenticationService;
    }

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public ICommand LoginCommand { get; }

    private async Task LoginAsync()
    {
        if (_authenticationService == null)
        {
            ErrorMessage = "Authentication service is not configured.";
            return;
        }

        var success = await _authenticationService.LoginAsync(Username, Password);
        ErrorMessage = success ? string.Empty : "Invalid username or password.";
    }
}


