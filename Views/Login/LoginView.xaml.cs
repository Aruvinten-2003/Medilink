using System.Windows.Controls;
using MediLink.ViewModels;

namespace MediLink.Views.Login;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();

        PasswordBox.PasswordChanged += (_, _) =>
        {
            if (DataContext is LoginViewModel viewModel)
            {
                viewModel.Password = PasswordBox.Password;
            }
        };
    }
}

