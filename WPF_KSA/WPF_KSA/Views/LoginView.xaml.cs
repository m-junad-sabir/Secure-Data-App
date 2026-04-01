using System.Windows;
using WPF_KSA.ViewModels;
using WPF_KSA.Services.Implementations;

namespace WPF_KSA.Views;

public partial class LoginView : Window
{
    public LoginView()
    {
        InitializeComponent();
        var authService = new MockAuthenticationService();
        var loginVm = new LoginViewModel(authService);
        DataContext = loginVm;
        
        loginVm.LoginResult += (s, success) =>
        {
            if (success)
            {
                DialogResult = true;
                Close();
            }
        };
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
        {
            vm.Password = PasswordBox.Password;
        }
    }
}
