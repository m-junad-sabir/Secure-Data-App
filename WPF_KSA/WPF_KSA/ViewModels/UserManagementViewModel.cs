using System.Collections.ObjectModel;
using System.Windows.Input;
using WPF_KSA.Models;
using WPF_KSA.Services;

namespace WPF_KSA.ViewModels;

public class UserManagementViewModel : ViewModelBase
{
    private readonly IUserManagementService _userService;
    private ObservableCollection<User> _users = new();
    private User? _selectedUser;
    private bool _isLoading = false;
    private bool _isAddingUser = false;
    private string _newUsername = string.Empty;
    private string _newFullName = string.Empty;
    private string _newRole = "Viewer";
    private ICommand? _loadUsersCommand;
    private ICommand? _addUserCommand;
    private ICommand? _deleteUserCommand;
    private ICommand? _toggleAddUserCommand;

    public ObservableCollection<User> Users
    {
        get => _users;
        set => SetProperty(ref _users, value);
    }

    public User? SelectedUser
    {
        get => _selectedUser;
        set => SetProperty(ref _selectedUser, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public bool IsAddingUser
    {
        get => _isAddingUser;
        set => SetProperty(ref _isAddingUser, value);
    }

    public string NewUsername
    {
        get => _newUsername;
        set => SetProperty(ref _newUsername, value);
    }

    public string NewFullName
    {
        get => _newFullName;
        set => SetProperty(ref _newFullName, value);
    }

    public string NewRole
    {
        get => _newRole;
        set => SetProperty(ref _newRole, value);
    }

    public ICommand LoadUsersCommand => _loadUsersCommand ??= new AsyncRelayCommand(ExecuteLoadUsersAsync);
    public ICommand AddUserCommand => _addUserCommand ??= new AsyncRelayCommand(ExecuteAddUserAsync);
    public ICommand DeleteUserCommand => _deleteUserCommand ??= new AsyncRelayCommand(ExecuteDeleteUserAsync);
    public ICommand ToggleAddUserCommand => _toggleAddUserCommand ??= new RelayCommand(_ => ExecuteToggleAddUser());

    public UserManagementViewModel(IUserManagementService userService)
    {
        _userService = userService;
    }

    private async Task ExecuteLoadUsersAsync()
    {
        IsLoading = true;
        try
        {
            var users = await _userService.GetAllUsersAsync();
            Users = new ObservableCollection<User>(users);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ExecuteAddUserAsync()
    {
        if (string.IsNullOrWhiteSpace(NewUsername) || string.IsNullOrWhiteSpace(NewFullName))
            return;

        var newUser = new User
        {
            Username = NewUsername,
            FullName = NewFullName,
            Role = NewRole,
            IsActive = true
        };

        var result = await _userService.AddUserAsync(newUser);
        if (result)
        {
            await ExecuteLoadUsersAsync();
            NewUsername = string.Empty;
            NewFullName = string.Empty;
            NewRole = "Viewer";
            IsAddingUser = false;
        }
    }

    private async Task ExecuteDeleteUserAsync()
    {
        if (SelectedUser == null)
            return;

        var result = await _userService.DeleteUserAsync(SelectedUser.Id);
        if (result)
        {
            Users.Remove(SelectedUser);
            SelectedUser = null;
        }
    }

    private void ExecuteToggleAddUser()
    {
        IsAddingUser = !IsAddingUser;
        if (!IsAddingUser)
        {
            NewUsername = string.Empty;
            NewFullName = string.Empty;
            NewRole = "Viewer";
        }
    }
}

public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Func<object?, bool>? _canExecute;

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

    public void Execute(object? parameter) => _execute(parameter);
}
