using WPF_KSA.Models;

namespace WPF_KSA.Services;

public interface IVaultService
{
    Task<List<VaultDrive>> GetConnectedDrivesAsync();
    Task<bool> InitializeVaultAsync(string drivePath);
    Task<bool> OpenVaultAsync(string drivePath, string password);
    Task LockVaultAsync();
    VaultStatus GetVaultStatus();
}
