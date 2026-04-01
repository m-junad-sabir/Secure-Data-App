using System.Text;
using System.Windows;
using WPF_KSA.ViewModels;

namespace WPF_KSA
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;
        }

        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.NavigateToDashboardView();
        }

        private void FilesButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.NavigateToFiles();
        }

        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.NavigateToUsers();
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.NavigateToSettings();
        }
    }
}