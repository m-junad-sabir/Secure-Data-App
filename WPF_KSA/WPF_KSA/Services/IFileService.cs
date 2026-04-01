using WPF_KSA.Models;

namespace WPF_KSA.Services;

public interface IFileService
{
    Task<List<VaultFile>> GetFilesAsync();
    Task<bool> DeleteFileAsync(int fileId);
    Task<bool> UploadFileAsync(string filePath);
    Task<bool> CreateFolderAsync(string folderName);
    Task<bool> DownloadFileAsync(int fileId, string savePath);
}
