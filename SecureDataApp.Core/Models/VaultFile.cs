namespace SecureDataApp.Core.Models
{
    public class VaultFile
    {
        public int Id { get; set; }
        public string? FileName { get; set; } // Added ?
        public string? FilePath { get; set; } // Added ?
        public string? FileType { get; set; } // Added ?
        public DateTime EncryptionDate { get; set; }
    }
}