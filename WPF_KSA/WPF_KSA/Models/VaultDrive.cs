namespace WPF_KSA.Models;

public class VaultDrive
{
    public string DriveName { get; set; } = string.Empty;
    public string DrivePath { get; set; } = string.Empty;
    public long TotalSize { get; set; }
    public long FreeSpace { get; set; }
    public VaultStatus Status { get; set; } = VaultStatus.NotInitialized;
}

public enum VaultStatus
{
    NotInitialized,
    Initialized,
    Locked,
    Unlocked
}
