using System.Collections.ObjectModel;
using WPF_KSA.Models;
using WPF_KSA.Services.Implementations;

namespace WPF_KSA.ViewModels;

public class VaultEncryptionViewModel : ViewModelBase
{
    private readonly MockFileService _fileService;
    private ObservableCollection<VaultProject> _projects = new();

    public ObservableCollection<VaultProject> Projects
    {
        get => _projects;
        set => SetProperty(ref _projects, value);
    }

    public VaultEncryptionViewModel()
    {
        _fileService = new MockFileService();
        LoadProjects();
    }

    private void LoadProjects()
    {
        Projects = _fileService.GetProjects();
    }
}
