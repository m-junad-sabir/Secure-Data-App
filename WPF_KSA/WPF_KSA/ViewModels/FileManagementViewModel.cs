using System.Collections.ObjectModel;
using System.Windows.Input;
using WPF_KSA.Models;
using WPF_KSA.Services;
using WPF_KSA.Services.Implementations;
using WPF_KSA.Views;

namespace WPF_KSA.ViewModels;

public class FileManagementViewModel : ViewModelBase
{
    private readonly MockFileService _fileService;
    private readonly IAuthorizationService _authService;
    private string _currentUserRole = "Viewer";
    private ObservableCollection<VaultProject> _projects = new();
    private VaultFile? _selectedFile;
    private bool _isLoading = false;
    private ICommand? _loadFilesCommand;
    private ICommand? _loadProjectsCommand;
    private ICommand? _deleteFileCommand;
    private ICommand? _uploadFileCommand;
    private ICommand? _createFolderCommand;
    private ICommand? _viewEncryptionCommand;

    public ObservableCollection<VaultProject> Projects
    {
        get => _projects;
        set => SetProperty(ref _projects, value);
    }

    public VaultFile? SelectedFile
    {
        get => _selectedFile;
        set => SetProperty(ref _selectedFile, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public string CurrentUserRole
    {
        get => _currentUserRole;
        set => SetProperty(ref _currentUserRole, value);
    }

    public bool CanUpload => _authService.CanUploadFiles(CurrentUserRole);
    public bool CanDelete => _authService.CanDeleteFiles(CurrentUserRole);
    public bool CanEdit => _authService.CanEditFiles(CurrentUserRole);

    public ICommand LoadFilesCommand => _loadFilesCommand ??= new AsyncRelayCommand(ExecuteLoadFilesAsync);
    public ICommand LoadProjectsCommand => _loadProjectsCommand ??= new AsyncRelayCommand(ExecuteLoadProjectsAsync);
    public ICommand DeleteFileCommand => _deleteFileCommand ??= new AsyncRelayCommand(ExecuteDeleteFileAsync);
    public ICommand UploadFileCommand => _uploadFileCommand ??= new AsyncRelayCommand(ExecuteUploadFileAsync);
    public ICommand CreateFolderCommand => _createFolderCommand ??= new AsyncRelayCommand(ExecuteCreateFolderAsync);
    public ICommand ViewEncryptionCommand => _viewEncryptionCommand ??= new RelayCommand(_ => ExecuteViewEncryption());

    public event EventHandler<object>? ShowEncryptionView;

    public FileManagementViewModel(MockFileService fileService, IAuthorizationService authService)
    {
        _fileService = fileService;
        _authService = authService;
    }

    public FileManagementViewModel()
    {
        _fileService = new MockFileService();
        _authService = new MockAuthorizationService();
    }

    private async Task ExecuteLoadFilesAsync()
    {
        IsLoading = true;
        try
        {
            var files = await _fileService.GetFilesAsync();
            // This is the legacy flat file loading
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ExecuteLoadProjectsAsync()
    {
        IsLoading = true;
        try
        {
            Projects = _fileService.GetProjects();
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ExecuteDeleteFileAsync()
    {
        if (SelectedFile == null || !CanDelete)
            return;

        IsLoading = true;
        try
        {
            var result = await _fileService.DeleteFileAsync(SelectedFile.Id);
            if (result)
            {
                SelectedFile = null;
                // Reload projects
                await ExecuteLoadProjectsAsync();
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ExecuteUploadFileAsync()
    {
        if (!CanUpload)
            return;

        // Mock file upload
        await _fileService.UploadFileAsync("MockFile.pdf");
        await ExecuteLoadProjectsAsync();
    }

    private async Task ExecuteCreateFolderAsync()
    {
        if (!CanUpload)
            return;

        await _fileService.CreateFolderAsync("NewFolder");
        await ExecuteLoadProjectsAsync();
    }

    private void ExecuteViewEncryption()
    {
        ShowEncryptionView?.Invoke(this, new VaultEncryptionViewModel());
    }
}
