using System;
using System.Windows;
using System.Windows.Controls;
using SecureDataApp.Core.Models;     // Fixes VaultFile error
using SecureDataApp.Core.Services;
using ui = Wpf.Ui.Controls;          // Fixes the 'ui' namespace error

namespace SecureDataApp.Core.Views
{
    public partial class DashboardPage : Page
    {
        private readonly DatabaseService _dbService;

        public DashboardPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            
            LoadLogs();

            // Set the login text explicitly
             LoginStatusText.Text = "Connected User: Admin (Secure Session)";
        }
        

        private void LoadLogs()
            {
                // 1. Get the Audit Logs (Right Side)
                var logs = _dbService.GetRecentLogs();
                LogsList.ItemsSource = logs;

                // 2. Get the Vault Files (Left Side)
                // Add this line to fill the DataGrid!
                var files = _dbService.GetAllFiles();
                FileDataGrid.ItemsSource = files;

                // 3. Update the Stats Counter
                int totalLogs = _dbService.GetTotalLogCount();
                FileCountText.Text = totalLogs.ToString("N0");
            }
        private void TestLog_Click(object sender, RoutedEventArgs e)
        {
            _dbService.LogEvent("SECURITY ALERT", "Manual simulation of a blocked threat.", "Danger");
        }


        // --- LANGUAGE LOGIC ---
            private void SetEnglish_Click(object sender, RoutedEventArgs e)
            {
                SwitchLanguage("en");
            }

            private void SetArabic_Click(object sender, RoutedEventArgs e)
            {
                SwitchLanguage("ar");
            }

            private void SwitchLanguage(string langCode)
            {
                try 
                {
                    // 1. Flip the UI Direction
                    this.FlowDirection = (langCode == "ar") ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

                    // 2. Create the path to your resource files
                    // Use the 'pack' URI to ensure WPF finds it inside the compiled project
                    var dictUri = new Uri($"pack://application:,,,/Resources/StringResources.{langCode}.xaml", UriKind.Absolute);
                    var newLangDict = new ResourceDictionary { Source = dictUri };

                    // 3. Get the App's current dictionaries
                    var appDicts = Application.Current.Resources.MergedDictionaries;

                    // 4. Remove ONLY the old language dictionary (keep the WPF-UI theme)
                    for (int i = appDicts.Count - 1; i >= 0; i--)
                    {
                        if (appDicts[i].Source != null && appDicts[i].Source.OriginalString.Contains("StringResources"))
                        {
                            appDicts.RemoveAt(i);
                        }
                    }

                    // 5. Add the new language
                    appDicts.Add(newLangDict);

                    // 6. Manual update for the "Logged in" bar (since it's usually dynamic)
                    if (LoginStatusText != null)
                    {
                        LoginStatusText.Text = (langCode == "ar") ? "تم تسجيل الدخول باسم: المسؤول" : "Logged in as: Admin";
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show("Translation Error: " + ex.Message);
                }
            }
        private void AddFile_Click(object sender, RoutedEventArgs e)
            {
                var openFileDialog = new Microsoft.Win32.OpenFileDialog();
                if (openFileDialog.ShowDialog() == true)
                {
                    string name = openFileDialog.SafeFileName;
                    string path = openFileDialog.FileName;

                    // Save to SQLite
                    _dbService.AddFileToVault(name, path);
                    
                    // Refresh UI
                    LoadLogs(); 
                    
                    System.Windows.MessageBox.Show($"File '{name}' is now registered in the KSA Secure Vault.", "Database Updated");
                }
            }

            private void DownloadFile_Click(object sender, RoutedEventArgs e)
            {
                // Check if the button and data exist
                if (sender is FrameworkElement element && element.DataContext is VaultFile selectedFile)
                {
                    var saveFileDialog = new Microsoft.Win32.SaveFileDialog { FileName = selectedFile.FileName };

                    // Ensure Path and SafeFileName are not null before copying
                    if (saveFileDialog.ShowDialog() == true && !string.IsNullOrEmpty(selectedFile.FilePath))
                    {
                        try 
                        {
                           // Change your File.Copy line to this:
                            if (!string.IsNullOrEmpty(saveFileDialog.FileName))
                            {
                                System.IO.File.Copy(selectedFile.FilePath, saveFileDialog.FileName, true);
                            }
                            _dbService.LogEvent("File Exported", $"Downloaded {selectedFile.FileName}", "Success");
                        }
                        catch (Exception ex) 
                        {
                            System.Windows.MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                }
            }
    }
}