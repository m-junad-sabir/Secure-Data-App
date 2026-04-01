# Architecture Guide - Clean MVVM Implementation

## Application Flow

### 1. Startup Flow
```
App.xaml.cs
    ?
MainWindow.xaml ? MainWindow.xaml.cs
    ?
MainViewModel (initializes navigation)
    ?
LoginViewModel (first screen)
```

### 2. Authentication Flow
```
LoginView (user enters credentials)
    ?
LoginViewModel.LoginCommand
    ?
MockAuthenticationService.AuthenticateAsync()
    ?
Success ? Navigate to VaultSelection
Failure ? Show error message
```

### 3. Vault Selection Flow
```
VaultSelectionView
    ?
VaultSelectionViewModel.LoadDrivesCommand
    ?
MockVaultService.GetConnectedDrivesAsync()
    ?
Display drives list
    ?
User selects: Initialize or Open Vault
    ?
MockVaultService operations
    ?
Success ? Navigate to Dashboard
```

### 4. Main Application Flow (After Login)
```
MainWindow (shell with sidebar)
    ??? Navigation buttons
    ??? ContentControl (displays current view)
        ?
Dashboard | Files | Users | Settings
    ?
Each view binds to corresponding ViewModel
```

## Data Flow Example: File Management

```
UserManagementView.xaml
    ?
    ?? xaml binds to UserManagementViewModel
        ?
        ?? ItemsSource="{Binding Users}" 
        ?   (ObservableCollection<User>)
        ?
        ?? Command="{Binding LoadUsersCommand}"
        ?   (ICommand)
        ?
        ?? Command="{Binding DeleteUserCommand}"
            (ICommand)
            ?
            ?
UserManagementViewModel
    ?
    ?? public ObservableCollection<User> Users { get; set; }
    ?
    ?? public ICommand LoadUsersCommand
    ?   ?? Calls: _userService.GetAllUsersAsync()
    ?   ?? Updates: Users collection
    ?
    ?? public ICommand DeleteUserCommand
        ?? Calls: _userService.DeleteUserAsync(selectedUser.Id)
            ?
            ?
MockUserManagementService
    ?
    ?? private List<User> _users (mock database)
        ?? GetAllUsersAsync() ? returns List
        ?? AddUserAsync() ? adds to List
        ?? DeleteUserAsync() ? removes from List
        ?? UpdateUserAsync() ? modifies in List
```

## Service Interfaces & Implementation

### IAuthenticationService
```csharp
Task<bool> AuthenticateAsync(string username, string password)
Task LogoutAsync()
Session? GetCurrentSession()
```
**Implementation**: MockAuthenticationService
- Stores 3 hardcoded users
- Returns Session object on success
- No password encryption (mock only)

### IAuthorizationService
```csharp
bool CanUploadFiles(string userRole)
bool CanDeleteFiles(string userRole)
bool CanManageUsers(string userRole)
bool CanEditFiles(string userRole)
```
**Implementation**: MockAuthorizationService
- Simple role-based checks
- Admin = full access
- Editor = upload/edit only
- Viewer = read-only

### IVaultService
```csharp
Task<List<VaultDrive>> GetConnectedDrivesAsync()
Task<bool> InitializeVaultAsync(string drivePath)
Task<bool> OpenVaultAsync(string drivePath, string password)
Task LockVaultAsync()
VaultStatus GetVaultStatus()
```
**Implementation**: MockVaultService
- Returns 2 mock drives
- Simulates vault initialization
- Password check: "vault123"
- Tracks vault status

### IFileService
```csharp
Task<List<VaultFile>> GetFilesAsync()
Task<bool> DeleteFileAsync(int fileId)
Task<bool> UploadFileAsync(string filePath)
Task<bool> CreateFolderAsync(string folderName)
Task<bool> DownloadFileAsync(int fileId, string savePath)
```
**Implementation**: MockFileService
- Returns 4 mock files
- Simulates CRUD operations
- File list modifiable

### IUserManagementService
```csharp
Task<List<User>> GetAllUsersAsync()
Task<bool> AddUserAsync(User user)
Task<bool> DeleteUserAsync(int userId)
Task<bool> UpdateUserAsync(User user)
```
**Implementation**: MockUserManagementService
- Returns 4 mock users
- Supports user CRUD
- In-memory storage

### ILocalizationService
```csharp
string GetString(string key)
void SetLanguage(string languageCode)
string CurrentLanguage { get; }
bool IsRTL { get; }
```
**Implementation**: LocalizationService
- Switches between en/ar
- Updates FlowDirection dynamically
- Sets CultureInfo

## ViewModel Hierarchy

### ViewModelBase
```csharp
public class ViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected void OnPropertyChanged(string name)
    protected bool SetProperty<T>(ref T field, T value)
}
```
Provides:
- Change notification for data binding
- Helper methods for property updates

### Specific ViewModels

**LoginViewModel**
- Username, Password properties
- LoginCommand (async)
- ErrorMessage property
- LoginResult event

**VaultSelectionViewModel**
- Drives (ObservableCollection)
- SelectedDrive property
- VaultPassword property
- LoadDrivesCommand, InitializeVaultCommand, OpenVaultCommand
- VaultReady event

**DashboardViewModel**
- LoggedInUser, UserRole, VaultStatus properties
- LogoutCommand
- LogoutRequested event
- Displays current session info

**FileManagementViewModel**
- Files (ObservableCollection<VaultFile>)
- SelectedFile property
- CanUpload, CanDelete, CanEdit properties
- LoadFilesCommand, DeleteFileCommand, UploadFileCommand, CreateFolderCommand
- Role-based permission checks

**UserManagementViewModel**
- Users (ObservableCollection<User>)
- IsAddingUser property (toggle add form)
- NewUsername, NewFullName, NewRole properties
- LoadUsersCommand, AddUserCommand, DeleteUserCommand, ToggleAddUserCommand

**SettingsViewModel**
- CurrentLanguage property
- AutoLogout, AutoLogoutMinutes properties
- ChangeLanguageCommand
- Integrates with LocalizationService

**MainViewModel**
- CurrentViewModel (object)
- Handles navigation between views
- Initializes other ViewModels
- Manages login flow

## Navigation Architecture

### ContentControl Binding
```xaml
<ContentControl Grid.Column="1" Content="{Binding CurrentViewModel}"/>
```

### Navigation Pattern
```csharp
public void NavigateToFiles()
{
    var fileVm = new FileManagementViewModel(...);
    var fileView = new FileManagementView();
    fileView.DataContext = fileVm;
    CurrentViewModel = fileView;
}
```

Views are created as full UserControl instances, not just ViewModels. This allows:
- Custom XAML layouts per view
- Code-behind for complex interactions (e.g., PasswordBox)
- Proper WPF lifecycle management

## XAML Converters

### BoolToVisibilityConverter
Converts boolean to Visible/Collapsed

### InverseBoolConverter
Inverts boolean values (for Enabled states)

### CountToVisibilityConverter
Hides UI when collection count = 0

### ToggleButtonTextConverter
Switches button text based on boolean state

## Command Implementation

### AsyncRelayCommand
```csharp
new AsyncRelayCommand(async () => {
    // async operation
})
```

### RelayCommand
```csharp
new RelayCommand((param) => {
    // sync operation
})
```

Both implements ICommand and support CanExecute checking.

## Testing the MVP

**Login Screen**
- Try credentials: admin/admin123
- Try invalid: admin/wrong
- Observe error messages

**Vault Selection**
- Click "Load Drives" to see mock drives
- Try "Initialize New Vault" on F:\
- Try "Open Existing Vault" on E:\ with password "vault123"

**File Management**
- As Admin/Editor: Upload/Delete enabled
- As Viewer: Upload/Delete disabled
- Click "Load Files" to populate list

**User Management**
- Click "Load Users" to see user list
- Click "Add New User" to show form
- Add/Delete users (mock only)

**Settings**
- Switch language: English ? Arabic
- Observe UI direction change (LTR ? RTL)
- Change AutoLogout settings

## Key Design Decisions

1. **Views as Objects**: Views are passed as objects (not just DataContext) to ContentControl for better WPF integration

2. **Observable Collections**: Used for all list data to support real-time UI updates

3. **Mock Services**: Implement interfaces so they can be swapped with real implementations later

4. **Async Operations**: Commands use async/await to simulate potential delay in real operations

5. **Session Model**: Simple in-memory session instead of JWT to keep MVP simple

6. **No MVVM Framework**: Uses plain WPF binding with custom base classes instead of external frameworks

## Extension Points

When moving to production, replace:
- MockAuthenticationService ? Real authentication with BCrypt
- MockVaultService ? Real vault ops with file system access
- MockFileService ? Real file operations with encryption
- MockUserManagementService ? SQLite backend
- MockAuthorizationService ? Database-driven RBAC
- LocalizationService ? Proper .resx resource files
