using WPF_KSA.Models;

namespace WPF_KSA.Services.Implementations;

public class MockAuthenticationService : IAuthenticationService
{
    private Session? _currentSession;

    // Mock users database
    private readonly List<(string username, string password, string fullName, string role)> _mockUsers = new()
    {
        ("admin", "admin123", "Administrator", "Admin"),
        ("editor", "editor123", "Editor User", "Editor"),
        ("viewer", "viewer123", "Viewer User", "Viewer")
    };

    public Task<bool> AuthenticateAsync(string username, string password)
    {
        var user = _mockUsers.FirstOrDefault(u => u.username == username && u.password == password);
        
        if (user != default)
        {
            _currentSession = new Session
            {
                UserId = _mockUsers.IndexOf(user) + 1,
                Username = user.username,
                FullName = user.fullName,
                Role = user.role,
                LoginTime = DateTime.Now,
                IsAuthenticated = true
            };
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    public Task LogoutAsync()
    {
        _currentSession = null;
        return Task.CompletedTask;
    }

    public Session? GetCurrentSession()
    {
        return _currentSession;
    }
}
