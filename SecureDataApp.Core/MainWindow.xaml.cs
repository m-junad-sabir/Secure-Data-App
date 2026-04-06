using System.Windows;

namespace SecureDataApp.Core
{
    public partial class MainWindow : Wpf.Ui.Controls.FluentWindow
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            // Close this window and go back to Login
            Views.LoginWindow login = new Views.LoginWindow();
            login.Show();
            this.Close();
        }
    }
    
}