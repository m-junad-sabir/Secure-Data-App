using WPF_KSA.Models;

namespace WPF_KSA.Services;

public interface IUserManagementService
{
    Task<List<User>> GetAllUsersAsync();
    Task<bool> AddUserAsync(User user);
    Task<bool> DeleteUserAsync(int userId);
    Task<bool> UpdateUserAsync(User user);
}
