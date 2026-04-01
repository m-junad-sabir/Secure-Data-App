using System.Collections.ObjectModel;
using System.Windows.Input;
using WPF_KSA.Models;
using WPF_KSA.Services;

namespace WPF_KSA.ViewModels;

public class VaultSelectionViewModel : ViewModelBase
{
    private readonly IVaultService _vaultService;
    private ObservableCollection<VaultDrive> _drives = new();
    private VaultDrive? _selectedDrive;
    private string _vaultPassword = string.Empty;
    private bool _isLoading = false;
    private string _statusMessage = string.Empty;
    private ICommand? _loadDrivesCommand;
    private ICommand? _initializeVaultCommand;
    private ICommand? _openVaultCommand;

    public ObservableCollection<VaultDrive> Drives
    {
        get => _drives;
        set => SetProperty(ref _drives, value);
    }

    public VaultDrive? SelectedDrive
    {
        get => _selectedDrive;
        set => SetProperty(ref _selectedDrive, value);
    }

    public string VaultPassword
    {
        get => _vaultPassword;
        set => SetProperty(ref _vaultPassword, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public ICommand LoadDrivesCommand => _loadDrivesCommand ??= new AsyncRelayCommand(ExecuteLoadDrivesAsync);
    public ICommand InitializeVaultCommand => _initializeVaultCommand ??= new AsyncRelayCommand(ExecuteInitializeVaultAsync);
    public ICommand OpenVaultCommand => _openVaultCommand ??= new AsyncRelayCommand(ExecuteOpenVaultAsync);

    public event EventHandler<bool>? VaultReady;

    public VaultSelectionViewModel(IVaultService vaultService)
    {
        _vaultService = vaultService;
    }

    private async Task ExecuteLoadDrivesAsync()
    {
        IsLoading = true;
        try
        {
            var drives = await _vaultService.GetConnectedDrivesAsync();
            Drives = new ObservableCollection<VaultDrive>(drives);
            StatusMessage = $"Found {drives.Count} drive(s)";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ExecuteInitializeVaultAsync()
    {
        if (SelectedDrive == null)
        {
            StatusMessage = "Please select a drive";
            return;
        }

        IsLoading = true;
        try
        {
            var result = await _vaultService.InitializeVaultAsync(SelectedDrive.DrivePath);
            if (result)
            {
                StatusMessage = "Vault initialized successfully";
                VaultReady?.Invoke(this, true);
            }
            else
            {
                StatusMessage = "Failed to initialize vault";
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ExecuteOpenVaultAsync()
    {
        if (SelectedDrive == null)
        {
            StatusMessage = "Please select a drive";
            return;
        }

        if (string.IsNullOrEmpty(VaultPassword))
        {
            StatusMessage = "Please enter vault password";
            return;
        }

        IsLoading = true;
        try
        {
            var result = await _vaultService.OpenVaultAsync(SelectedDrive.DrivePath, VaultPassword);
            if (result)
            {
                StatusMessage = "Vault unlocked successfully";
                VaultReady?.Invoke(this, true);
            }
            else
            {
                StatusMessage = "Invalid vault password";
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
}
