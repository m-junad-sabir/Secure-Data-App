using WPF_KSA.Models;

namespace WPF_KSA.Services.Implementations;

public class MockVaultService : IVaultService
{
    private VaultStatus _vaultStatus = VaultStatus.NotInitialized;

    public Task<List<VaultDrive>> GetConnectedDrivesAsync()
    {
        var drives = new List<VaultDrive>
        {
            new()
            {
                DriveName = "Secure Vault (E:)",
                DrivePath = "E:\\",
                TotalSize = 1000000000,
                FreeSpace = 500000000,
                Status = VaultStatus.Locked
            },
            new()
            {
                DriveName = "External Drive (F:)",
                DrivePath = "F:\\",
                TotalSize = 2000000000,
                FreeSpace = 1500000000,
                Status = VaultStatus.NotInitialized
            }
        };

        return Task.FromResult(drives);
    }

    public Task<bool> InitializeVaultAsync(string drivePath)
    {
        _vaultStatus = VaultStatus.Locked;
        return Task.FromResult(true);
    }

    public Task<bool> OpenVaultAsync(string drivePath, string password)
    {
        if (password == "vault123")
        {
            _vaultStatus = VaultStatus.Unlocked;
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    public Task LockVaultAsync()
    {
        _vaultStatus = VaultStatus.Locked;
        return Task.CompletedTask;
    }

    public VaultStatus GetVaultStatus()
    {
        return _vaultStatus;
    }
}
