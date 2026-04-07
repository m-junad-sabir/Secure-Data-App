namespace SecureDataApp.Core.Models
{
    public class VaultFile
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string? FileType { get; set; }
        public byte[]? FileData { get; set; } // Add this for binary storage
        public DateTime EncryptionDate { get; set; }
    }
}