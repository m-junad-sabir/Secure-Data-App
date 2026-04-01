using WPF_KSA.Models;

namespace WPF_KSA.Services.Implementations;

public class MockUserManagementService : IUserManagementService
{
    private readonly List<User> _users = new()
    {
        new()
        {
            Id = 1,
            Username = "admin",
            FullName = "Administrator",
            Role = "Admin",
            IsActive = true,
            CreatedDate = DateTime.Now.AddDays(-30)
        },
        new()
        {
            Id = 2,
            Username = "editor",
            FullName = "Editor User",
            Role = "Editor",
            IsActive = true,
            CreatedDate = DateTime.Now.AddDays(-20)
        },
        new()
        {
            Id = 3,
            Username = "viewer",
            FullName = "Viewer User",
            Role = "Viewer",
            IsActive = true,
            CreatedDate = DateTime.Now.AddDays(-15)
        },
        new()
        {
            Id = 4,
            Username = "sarah",
            FullName = "Sarah Ahmed",
            Role = "Editor",
            IsActive = true,
            CreatedDate = DateTime.Now.AddDays(-10)
        }
    };

    public Task<List<User>> GetAllUsersAsync()
    {
        return Task.FromResult(new List<User>(_users));
    }

    public Task<bool> AddUserAsync(User user)
    {
        user.Id = _users.Max(u => u.Id) + 1;
        user.CreatedDate = DateTime.Now;
        _users.Add(user);
        return Task.FromResult(true);
    }

    public Task<bool> DeleteUserAsync(int userId)
    {
        var user = _users.FirstOrDefault(u => u.Id == userId);
        if (user != null)
        {
            _users.Remove(user);
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    public Task<bool> UpdateUserAsync(User user)
    {
        var existingUser = _users.FirstOrDefault(u => u.Id == user.Id);
        if (existingUser != null)
        {
            existingUser.FullName = user.FullName;
            existingUser.Role = user.Role;
            existingUser.IsActive = user.IsActive;
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }
}
