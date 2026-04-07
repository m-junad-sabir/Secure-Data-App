using System;
using System.Windows;
using WpfUi = Wpf.Ui.Controls; 

namespace SecureDataApp.Core.Views
{
    public partial class LoginWindow : WpfUi.FluentWindow
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // --- WINDOW CONTROLS (Only one copy of each!) ---

        private void Minimize_App(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void Maximize_App(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
                this.WindowState = WindowState.Normal;
            else
                this.WindowState = WindowState.Maximized;
        }

        private void Close_App(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // --- LANGUAGE LOGIC ---

        private void SetEnglish_Click(object sender, RoutedEventArgs e)
        {
            App.ChangeLanguage("en");
        }

        private void SetArabic_Click(object sender, RoutedEventArgs e)
        {
            App.ChangeLanguage("ar");
        }

        // --- LOGIN LOGIC ---

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsernameBox.Text == "admin" && PasswordBox.Password == "password")
            {
                MainWindow main = new MainWindow();
                main.Show();
                this.Close();
            }
            else
            {
                System.Windows.MessageBox.Show("Invalid Credentials", "Security Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}