using WPF_KSA.Models;

namespace WPF_KSA.Services;

public interface IAuthenticationService
{
    Task<bool> AuthenticateAsync(string username, string password);
    Task LogoutAsync();
    Session? GetCurrentSession();
}
