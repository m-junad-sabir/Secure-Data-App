using System.Windows.Input;
using WPF_KSA.Services;
using WPF_KSA.Services.Implementations;

namespace WPF_KSA.ViewModels;

public class DashboardViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authService;
    private readonly IVaultService _vaultService;
    private string _loggedInUser = string.Empty;
    private string _userRole = string.Empty;
    private string _vaultStatus = string.Empty;
    private ICommand? _logoutCommand;

    public string LoggedInUser
    {
        get => _loggedInUser;
        set => SetProperty(ref _loggedInUser, value);
    }

    public string UserRole
    {
        get => _userRole;
        set => SetProperty(ref _userRole, value);
    }

    public string VaultStatus
    {
        get => _vaultStatus;
        set => SetProperty(ref _vaultStatus, value);
    }

    public ICommand LogoutCommand => _logoutCommand ??= new AsyncRelayCommand(ExecuteLogoutAsync);

    public event EventHandler? LogoutRequested;

    public DashboardViewModel(IAuthenticationService authService, IVaultService vaultService)
    {
        _authService = authService;
        _vaultService = vaultService;
        InitializeUser();
    }

    private void InitializeUser()
    {
        var session = _authService.GetCurrentSession();
        if (session != null)
        {
            LoggedInUser = session.FullName;
            UserRole = session.Role;
        }

        var status = _vaultService.GetVaultStatus();
        VaultStatus = status.ToString();
    }

    private async Task ExecuteLogoutAsync()
    {
        await _authService.LogoutAsync();
        LogoutRequested?.Invoke(this, EventArgs.Empty);
    }
}
