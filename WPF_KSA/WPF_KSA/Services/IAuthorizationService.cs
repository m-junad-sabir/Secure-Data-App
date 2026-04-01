using WPF_KSA.Models;

namespace WPF_KSA.Services;

public interface IAuthorizationService
{
    bool CanUploadFiles(string userRole);
    bool CanDeleteFiles(string userRole);
    bool CanManageUsers(string userRole);
    bool CanEditFiles(string userRole);
}
