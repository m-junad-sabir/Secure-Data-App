namespace WPF_KSA.Models;

public class Session
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime LoginTime { get; set; } = DateTime.Now;
    public bool IsAuthenticated { get; set; } = false;
}
