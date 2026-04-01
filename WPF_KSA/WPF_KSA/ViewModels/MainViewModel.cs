using WPF_KSA.Services;
using WPF_KSA.Services.Implementations;
using WPF_KSA.Views;

namespace WPF_KSA.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authService;
    private readonly IVaultService _vaultService;
    private object? _currentViewModel;
    private string _currentPage = "Login";

    public object? CurrentViewModel
    {
        get => _currentViewModel;
        set => SetProperty(ref _currentViewModel, value);
    }

    public string CurrentPage
    {
        get => _currentPage;
        set => SetProperty(ref _currentPage, value);
    }

    public MainViewModel()
    {
        _authService = new MockAuthenticationService();
        _vaultService = new MockVaultService();
        
        ShowLoginScreen();
    }

    private void ShowLoginScreen()
    {
        var loginVm = new LoginViewModel(_authService);
        loginVm.LoginResult += (s, success) =>
        {
            if (success)
            {
                NavigateToVaultSelection();
            }
        };

        CurrentViewModel = loginVm;
        CurrentPage = "Login";
    }

    private void NavigateToVaultSelection()
    {
        var vaultVm = new VaultSelectionViewModel(_vaultService);
        vaultVm.VaultReady += (s, ready) =>
        {
            if (ready)
            {
                NavigateToDashboardView();
            }
        };

        CurrentViewModel = vaultVm;
        CurrentPage = "VaultSelection";
    }

    public void NavigateToDashboardView()
    {
        var dashboard = new DashboardView();
        var dashboardVm = new DashboardViewModel(_authService, _vaultService);
        
        // Wire logout event to return to login
        dashboardVm.LogoutRequested += (s, e) =>
        {
            ShowLoginScreen();
        };
        
        dashboard.DataContext = dashboardVm;
        CurrentViewModel = dashboard;
        CurrentPage = "Dashboard";
    }

    public void NavigateToFiles()
    {
        var fileService = new MockFileService();
        var authService = new MockAuthorizationService();
        var session = _authService.GetCurrentSession();
        
        var fileVm = new FileManagementViewModel(fileService, authService);
        if (session != null)
        {
            fileVm.CurrentUserRole = session.Role;
        }

        // Wire encryption view navigation
        fileVm.ShowEncryptionView += (s, e) =>
        {
            if (e is VaultEncryptionViewModel encryptionVm)
            {
                var encryptionView = new VaultEncryptionView();
                encryptionView.DataContext = encryptionVm;
                CurrentViewModel = encryptionView;
                CurrentPage = "Encryption";
            }
        };

        var fileView = new FileManagementView();
        fileView.DataContext = fileVm;
        CurrentViewModel = fileView;
        CurrentPage = "Files";
    }

    public void NavigateToUsers()
    {
        var userService = new MockUserManagementService();
        var userVm = new UserManagementViewModel(userService);
        var userView = new UserManagementView();
        userView.DataContext = userVm;
        CurrentViewModel = userView;
        CurrentPage = "Users";
    }

    public void NavigateToSettings()
    {
        var settingsVm = new SettingsViewModel(LocalizationService.Instance);
        var settingsView = new SettingsView();
        settingsView.DataContext = settingsVm;
        CurrentViewModel = settingsView;
        CurrentPage = "Settings";
    }
}
