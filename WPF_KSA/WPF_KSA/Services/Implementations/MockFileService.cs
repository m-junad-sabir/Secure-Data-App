using System;
using System.Collections.ObjectModel;
using System.IO;
using WPF_KSA.Models;

namespace WPF_KSA.Services.Implementations;

public class MockFileService : IFileService
{
    private readonly ObservableCollection<VaultProject> _projects = new();
    private readonly List<VaultFile> _files = new();

    public MockFileService()
    {
        InitializeHierarchicalData();
    }

    private void InitializeHierarchicalData()
    {
        // Project 1: KSA-data
        var ksaProject = new VaultProject
        {
            Id = 1,
            ProjectName = "KSA-data",
            ProjectCode = "KSA-data",
            CreatedDate = DateTime.Now.AddDays(-30),
            IsEncrypted = true,
            EncryptionStatus = "Encrypted"
        };

        // Reports folder
        var reportsFolder = new VaultFile
        {
            Id = 1,
            FileName = "Reports",
            FileType = "Folder",
            IsFolder = true,
            ParentId = null,
            IsEncrypted = true,
            EncryptedName = "encrypted_reports_001"
        };

        reportsFolder.Children.Add(new VaultFile
        {
            Id = 11,
            FileName = "EOI.pdf",
            FileType = "PDF",
            FileSize = 2500000,
            UploadedDate = DateTime.Now.AddDays(-5),
            EncryptedName = "aX9f2k3m_pdf",
            ParentId = 1,
            IsFolder = false,
            IsEncrypted = true
        });

        reportsFolder.Children.Add(new VaultFile
        {
            Id = 12,
            FileName = "RFP.pdf",
            FileType = "PDF",
            FileSize = 3100000,
            UploadedDate = DateTime.Now.AddDays(-4),
            EncryptedName = "bY8h4n2p_pdf",
            ParentId = 1,
            IsFolder = false,
            IsEncrypted = true
        });

        reportsFolder.Children.Add(new VaultFile
        {
            Id = 13,
            FileName = "analytics.xlsx",
            FileType = "Excel",
            FileSize = 1800000,
            UploadedDate = DateTime.Now.AddDays(-3),
            EncryptedName = "cZ7j5q1r_xlsx",
            ParentId = 1,
            IsFolder = false,
            IsEncrypted = true
        });

        // Datasets folder
        var datasetsFolder = new VaultFile
        {
            Id = 2,
            FileName = "Datasets",
            FileType = "Folder",
            IsFolder = true,
            ParentId = null,
            IsEncrypted = true,
            EncryptedName = "encrypted_datasets_001"
        };

        datasetsFolder.Children.Add(new VaultFile
        {
            Id = 21,
            FileName = "landsat.tiff",
            FileType = "GeoTIFF",
            FileSize = 15000000,
            UploadedDate = DateTime.Now.AddDays(-7),
            EncryptedName = "dW6k3s4t_tif",
            ParentId = 2,
            IsFolder = false,
            IsEncrypted = true
        });

        datasetsFolder.Children.Add(new VaultFile
        {
            Id = 22,
            FileName = "parcels.MPKG",
            FileType = "MPKG",
            FileSize = 8500000,
            UploadedDate = DateTime.Now.AddDays(-6),
            EncryptedName = "eX5l6m7n_mpkg",
            ParentId = 2,
            IsFolder = false,
            IsEncrypted = true
        });

        datasetsFolder.Children.Add(new VaultFile
        {
            Id = 23,
            FileName = "file.geoTiff",
            FileType = "GeoTIFF",
            FileSize = 12000000,
            UploadedDate = DateTime.Now.AddDays(-5),
            EncryptedName = "fY7o8p9q_tif",
            ParentId = 2,
            IsFolder = false,
            IsEncrypted = true
        });

        datasetsFolder.Children.Add(new VaultFile
        {
            Id = 24,
            FileName = "file.geojson",
            FileType = "GeoJSON",
            FileSize = 2200000,
            UploadedDate = DateTime.Now.AddDays(-4),
            EncryptedName = "gZ8q9r0s_json",
            ParentId = 2,
            IsFolder = false,
            IsEncrypted = true
        });

        datasetsFolder.Children.Add(new VaultFile
        {
            Id = 25,
            FileName = "Hydro.model",
            FileType = "Model",
            FileSize = 5600000,
            UploadedDate = DateTime.Now.AddDays(-3),
            EncryptedName = "hA9r0s1t_model",
            ParentId = 2,
            IsFolder = false,
            IsEncrypted = true
        });

        datasetsFolder.Children.Add(new VaultFile
        {
            Id = 26,
            FileName = "Flood-Map.png",
            FileType = "PNG",
            FileSize = 4300000,
            UploadedDate = DateTime.Now.AddDays(-2),
            EncryptedName = "iB0s1t2u_png",
            ParentId = 2,
            IsFolder = false,
            IsEncrypted = true
        });

        ksaProject.RootFolders.Add(reportsFolder);
        ksaProject.RootFolders.Add(datasetsFolder);
        ksaProject.TotalSize = reportsFolder.Children.Sum(f => f.FileSize) + datasetsFolder.Children.Sum(f => f.FileSize);

        // Project 2: 3757-data (same structure)
        var project3757 = CreateProjectData("3757-data", "3757-data", 100, 2);
        
        // Project 3: 4641-data (same structure)
        var project4641 = CreateProjectData("4641-data", "4641-data", 200, 3);

        _projects.Add(ksaProject);
        _projects.Add(project3757);
        _projects.Add(project4641);
    }

    private VaultProject CreateProjectData(string projectName, string projectCode, int idOffset, int projectId)
    {
        var project = new VaultProject
        {
            Id = projectId,
            ProjectName = projectName,
            ProjectCode = projectCode,
            CreatedDate = DateTime.Now.AddDays(-20 - (projectId * 5)),
            IsEncrypted = true,
            EncryptionStatus = "Encrypted"
        };

        // Reports folder
        var reportsFolder = new VaultFile
        {
            Id = idOffset + 1,
            FileName = "Reports",
            FileType = "Folder",
            IsFolder = true,
            ParentId = null,
            IsEncrypted = true,
            EncryptedName = $"encrypted_reports_{idOffset:000}"
        };

        reportsFolder.Children.Add(new VaultFile
        {
            Id = idOffset + 11,
            FileName = "EOI.pdf",
            FileType = "PDF",
            FileSize = 2500000,
            UploadedDate = DateTime.Now.AddDays(-5),
            EncryptedName = $"aX9f2k3m_{idOffset}_pdf",
            ParentId = idOffset + 1,
            IsFolder = false,
            IsEncrypted = true
        });

        reportsFolder.Children.Add(new VaultFile
        {
            Id = idOffset + 12,
            FileName = "RFP.pdf",
            FileType = "PDF",
            FileSize = 3100000,
            UploadedDate = DateTime.Now.AddDays(-4),
            EncryptedName = $"bY8h4n2p_{idOffset}_pdf",
            ParentId = idOffset + 1,
            IsFolder = false,
            IsEncrypted = true
        });

        reportsFolder.Children.Add(new VaultFile
        {
            Id = idOffset + 13,
            FileName = "analytics.xlsx",
            FileType = "Excel",
            FileSize = 1800000,
            UploadedDate = DateTime.Now.AddDays(-3),
            EncryptedName = $"cZ7j5q1r_{idOffset}_xlsx",
            ParentId = idOffset + 1,
            IsFolder = false,
            IsEncrypted = true
        });

        // Datasets folder
        var datasetsFolder = new VaultFile
        {
            Id = idOffset + 2,
            FileName = "Datasets",
            FileType = "Folder",
            IsFolder = true,
            ParentId = null,
            IsEncrypted = true,
            EncryptedName = $"encrypted_datasets_{idOffset:000}"
        };

        datasetsFolder.Children.Add(new VaultFile
        {
            Id = idOffset + 21,
            FileName = "landsat.tiff",
            FileType = "GeoTIFF",
            FileSize = 15000000,
            UploadedDate = DateTime.Now.AddDays(-7),
            EncryptedName = $"dW6k3s4t_{idOffset}_tif",
            ParentId = idOffset + 2,
            IsFolder = false,
            IsEncrypted = true
        });

        datasetsFolder.Children.Add(new VaultFile
        {
            Id = idOffset + 22,
            FileName = "parcels.MPKG",
            FileType = "MPKG",
            FileSize = 8500000,
            UploadedDate = DateTime.Now.AddDays(-6),
            EncryptedName = $"eX5l6m7n_{idOffset}_mpkg",
            ParentId = idOffset + 2,
            IsFolder = false,
            IsEncrypted = true
        });

        datasetsFolder.Children.Add(new VaultFile
        {
            Id = idOffset + 23,
            FileName = "file.geoTiff",
            FileType = "GeoTIFF",
            FileSize = 12000000,
            UploadedDate = DateTime.Now.AddDays(-5),
            EncryptedName = $"fY7o8p9q_{idOffset}_tif",
            ParentId = idOffset + 2,
            IsFolder = false,
            IsEncrypted = true
        });

        datasetsFolder.Children.Add(new VaultFile
        {
            Id = idOffset + 24,
            FileName = "file.geojson",
            FileType = "GeoJSON",
            FileSize = 2200000,
            UploadedDate = DateTime.Now.AddDays(-4),
            EncryptedName = $"gZ8q9r0s_{idOffset}_json",
            ParentId = idOffset + 2,
            IsFolder = false,
            IsEncrypted = true
        });

        datasetsFolder.Children.Add(new VaultFile
        {
            Id = idOffset + 25,
            FileName = "Hydro.model",
            FileType = "Model",
            FileSize = 5600000,
            UploadedDate = DateTime.Now.AddDays(-3),
            EncryptedName = $"hA9r0s1t_{idOffset}_model",
            ParentId = idOffset + 2,
            IsFolder = false,
            IsEncrypted = true
        });

        datasetsFolder.Children.Add(new VaultFile
        {
            Id = idOffset + 26,
            FileName = "Flood-Map.png",
            FileType = "PNG",
            FileSize = 4300000,
            UploadedDate = DateTime.Now.AddDays(-2),
            EncryptedName = $"iB0s1t2u_{idOffset}_png",
            ParentId = idOffset + 2,
            IsFolder = false,
            IsEncrypted = true
        });

        project.RootFolders.Add(reportsFolder);
        project.RootFolders.Add(datasetsFolder);
        project.TotalSize = reportsFolder.Children.Sum(f => f.FileSize) + datasetsFolder.Children.Sum(f => f.FileSize);

        return project;
    }

    public ObservableCollection<VaultProject> GetProjects()
    {
        return _projects;
    }

    public Task<List<VaultFile>> GetFilesAsync()
    {
        return Task.FromResult(new List<VaultFile>(_files));
    }

    public Task<bool> DeleteFileAsync(int fileId)
    {
        var file = _files.FirstOrDefault(f => f.Id == fileId);
        if (file != null)
        {
            _files.Remove(file);
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    public Task<bool> UploadFileAsync(string filePath)
    {
        var fileName = Path.GetFileName(filePath);
        var newFile = new VaultFile
        {
            Id = _files.Max(f => f.Id) + 1,
            FileName = fileName,
            FileType = Path.GetExtension(filePath).TrimStart('.').ToUpper(),
            FileSize = 0,
            UploadedDate = DateTime.Now,
            EncryptedName = Guid.NewGuid().ToString()[..8],
            OwnerId = 1,
            IsFolder = false,
            IsEncrypted = true
        };

        _files.Add(newFile);
        return Task.FromResult(true);
    }

    public Task<bool> CreateFolderAsync(string folderName)
    {
        var newFolder = new VaultFile
        {
            Id = _files.Max(f => f.Id) + 1,
            FileName = folderName,
            FileType = "Folder",
            FileSize = 0,
            UploadedDate = DateTime.Now,
            EncryptedName = Guid.NewGuid().ToString()[..8],
            OwnerId = 1,
            IsFolder = true,
            IsEncrypted = true
        };

        _files.Add(newFolder);
        return Task.FromResult(true);
    }

    public Task<bool> DownloadFileAsync(int fileId, string savePath)
    {
        return Task.FromResult(true);
    }
}
