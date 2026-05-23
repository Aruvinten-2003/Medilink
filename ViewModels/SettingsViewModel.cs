using System.Windows.Input;
using MediLink.Commands;

namespace MediLink.ViewModels;

public class SettingsViewModel : ViewModelBase
{
    private string _serverName = "localhost";
    private string _databaseName = "MediLinkDb";
    private bool _useWindowsAuthentication = true;
    private string _statusMessage = string.Empty;

    public SettingsViewModel()
    {
        SaveSettingsCommand = new RelayCommand(SaveSettingsAsync);
    }

    public string ServerName
    {
        get => _serverName;
        set => SetProperty(ref _serverName, value);
    }

    public string DatabaseName
    {
        get => _databaseName;
        set => SetProperty(ref _databaseName, value);
    }

    public bool UseWindowsAuthentication
    {
        get => _useWindowsAuthentication;
        set => SetProperty(ref _useWindowsAuthentication, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public ICommand SaveSettingsCommand { get; }

    private Task SaveSettingsAsync()
    {
        StatusMessage = "Settings saved for this session.";
        return Task.CompletedTask;
    }
}


