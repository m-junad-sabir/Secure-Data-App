using System;
using System.Windows;
using Wpf.Ui.Controls;

namespace SecureDataApp.Core.Views
{
    public partial class LoginWindow : FluentWindow
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Use the specific namespace to avoid the "Ambiguous Reference" error
            if (UsernameBox.Text == "admin" && PasswordBox.Password == "password")
            {
                MainWindow dashboard = new MainWindow();
                dashboard.Show();
                this.Close();
            }
            else
            {
                System.Windows.MessageBox.Show(
                    "Invalid Credentials", 
                    "Security Error", 
                    System.Windows.MessageBoxButton.OK, 
                    System.Windows.MessageBoxImage.Error);
            }
        }
        private void SwitchToEnglish(object sender, RoutedEventArgs e) { }
        private void SwitchToArabic(object sender, RoutedEventArgs e) { }

        private void Minimize_App(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

            private void SetEnglish_Click(object sender, RoutedEventArgs e)
            {
                App.ChangeLanguage("en");
            }

            private void SetArabic_Click(object sender, RoutedEventArgs e)
            {
                App.ChangeLanguage("ar");
            }

        private void Close_App(object sender, RoutedEventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }
    }
}