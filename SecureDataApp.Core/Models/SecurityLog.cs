namespace SecureDataApp.Core.Models
{
    public class SecurityLog
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string? Action { get; set; }   // Added ?
        public string? Details { get; set; }  // Added ?
        public string? Severity { get; set; } // Added ?
    }
}