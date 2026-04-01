using System.Collections.ObjectModel;

namespace WPF_KSA.Models;

public class VaultFile
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadedDate { get; set; } = DateTime.Now;
    public string EncryptedName { get; set; } = string.Empty;
    public int OwnerId { get; set; }
    public bool IsFolder { get; set; } = false;
    public int? ParentId { get; set; }  // For hierarchical structure
    public ObservableCollection<VaultFile> Children { get; set; } = new();
    
    public bool IsEncrypted { get; set; } = true;  // New property for encryption status
}

public class VaultProject
{
    public int Id { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string ProjectCode { get; set; } = string.Empty;  // e.g., "KSA-data", "3757-data"
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public long TotalSize { get; set; }
    public ObservableCollection<VaultFile> RootFolders { get; set; } = new();
    public bool IsEncrypted { get; set; } = true;
    public string EncryptionStatus { get; set; } = "Encrypted";  // Encrypted, Decrypted, Encrypting
}
