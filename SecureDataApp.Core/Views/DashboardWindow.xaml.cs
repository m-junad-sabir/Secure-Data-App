using System.Windows;
using Wpf.Ui.Controls;
using Microsoft.Win32;
using SecureDataApp.Core.Services;

namespace SecureDataApp.Core.Views
{
    public partial class DashboardWindow : FluentWindow
    {
        private void SecureDrive_Click(object sender, RoutedEventArgs e)
{
    OpenFileDialog openFileDialog = new OpenFileDialog();
    if (openFileDialog.ShowDialog() == true)
    {
        string sourceFile = openFileDialog.FileName;
        string encryptedFile = sourceFile + ".enc";
        
        EncryptionService.EncryptFile(sourceFile, encryptedFile);
        
        System.Windows.MessageBox.Show($"File Encrypted Successfully!\nSaved as: {encryptedFile}", "KSA Secure Vault");
    }
}
        public DashboardWindow()
        {
            InitializeComponent();
            
            // Navigate to our Dashboard Page
            RootFrame.Navigate(new DashboardPage());
        }
    }
}