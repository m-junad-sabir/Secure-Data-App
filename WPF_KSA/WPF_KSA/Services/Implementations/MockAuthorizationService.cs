namespace WPF_KSA.Services.Implementations;

public class MockAuthorizationService : IAuthorizationService
{
    public bool CanUploadFiles(string userRole)
    {
        return userRole is "Admin" or "Editor";
    }

    public bool CanDeleteFiles(string userRole)
    {
        return userRole is "Admin" or "Editor";
    }

    public bool CanManageUsers(string userRole)
    {
        return userRole == "Admin";
    }

    public bool CanEditFiles(string userRole)
    {
        return userRole is "Admin" or "Editor";
    }
}
