using System;
using System.Windows;
using System.Windows.Controls;
using SecureDataApp.Core.Models; 
using SecureDataApp.Core.Services;
using ui = Wpf.Ui.Controls; 

namespace SecureDataApp.Core.Views
{
    public partial class DashboardPage : Page
    {
        // Use consistent naming: _dbService
        private readonly DatabaseService _dbService;

        public DashboardPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            
            // Initial UI Load
            RefreshAllData();

            // Explicit status text
            LoginStatusText.Text = "Connected User: Admin (Secure Session)";
        }

        private void RefreshAllData()
        {
            try 
            {
                // 1. Refresh Vault Table (Left)
                var files = _dbService.GetAllFiles();
                FileDataGrid.ItemsSource = files;

                // 2. Refresh Audit Logs (Right)
                var logs = _dbService.GetRecentLogs();
                LogsList.ItemsSource = logs;

                // 3. Update Stats Counter
                // We use the count of files for the "Protected Files" card
                FileCountText.Text = files.Count.ToString("N0");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Refresh Error: " + ex.Message);
            }
        }

        private void AddFile_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Filter = "All Files (*.*)|*.*";
            
            if (openFileDialog.ShowDialog() == true)
            {
                try 
                {
                    string fullPath = openFileDialog.FileName;
                    string fileName = System.IO.Path.GetFileName(fullPath);

                    // Save the ACTUAL file bytes to SQLite
                    _dbService.AddFileToVault(fileName, fullPath);
                    
                    // Refresh the screen
                    RefreshAllData(); 
                    
                    _dbService.LogEvent("File Secured", $"Added {fileName} to portable vault.", "Success");
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show("Upload Error: " + ex.Message);
                }
            }
        }

        private void DownloadFile_Click(object sender, RoutedEventArgs e)
        {
            // Identify which file was clicked in the DataGrid
            if (sender is FrameworkElement element && element.DataContext is VaultFile selectedFile)
            {
                var saveFileDialog = new Microsoft.Win32.SaveFileDialog 
                { 
                    FileName = selectedFile.FileName,
                    Title = "Export File from Secure Vault"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    try 
                    {
                        // 1. Pull the raw bytes out of the SQLite Database BLOB
                        byte[] fileData = _dbService.GetFileData(selectedFile.Id);

                        if (fileData != null)
                        {
                            // 2. Reconstruct the file on the PC/USB
                            System.IO.File.WriteAllBytes(saveFileDialog.FileName, fileData);
                            
                            _dbService.LogEvent("File Exported", $"Exported {selectedFile.FileName} to disk.", "Info");
                            System.Windows.MessageBox.Show("File exported successfully!", "KSA Vault");
                        }
                    }
                    catch (Exception ex) 
                    {
                        System.Windows.MessageBox.Show("Export Error: " + ex.Message);
                    }
                }
            }
        }

        private void TestLog_Click(object sender, RoutedEventArgs e)
        {
            _dbService.LogEvent("SECURITY ALERT", "Manual simulation of a blocked threat.", "Danger");
            RefreshAllData();
        }

        // --- LANGUAGE LOGIC ---
        private void SetEnglish_Click(object sender, RoutedEventArgs e) => SwitchLanguage("en");
        private void SetArabic_Click(object sender, RoutedEventArgs e) => SwitchLanguage("ar");

        private void SwitchLanguage(string langCode)
        {
            try 
            {
                this.FlowDirection = (langCode == "ar") ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
                var dictUri = new Uri($"pack://application:,,,/Resources/StringResources.{langCode}.xaml", UriKind.Absolute);
                var newLangDict = new ResourceDictionary { Source = dictUri };
                var appDicts = Application.Current.Resources.MergedDictionaries;

                for (int i = appDicts.Count - 1; i >= 0; i--)
                {
                    if (appDicts[i].Source != null && appDicts[i].Source.OriginalString.Contains("StringResources"))
                        appDicts.RemoveAt(i);
                }
                appDicts.Add(newLangDict);

                if (LoginStatusText != null)
                    LoginStatusText.Text = (langCode == "ar") ? "تم تسجيل الدخول باسم: المسؤول" : "Logged in as: Admin";
            }
            catch (Exception ex) { System.Windows.MessageBox.Show("Translation Error: " + ex.Message); }
        }

        // --- WINDOW CONTROLS ---
        private void Minimize_App(object sender, RoutedEventArgs e) => Window.GetWindow(this).WindowState = WindowState.Minimized;
        private void Close_App(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
        private void Maximize_App(object sender, RoutedEventArgs e) 
        {
            var win = Window.GetWindow(this);
            win.WindowState = (win.WindowState == WindowState.Maximized) ? WindowState.Normal : WindowState.Maximized;
        }
    }
}