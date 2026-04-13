using System.Text;
using FinalTask.Interfaces;

namespace FinalTask.Services;

public class FileSystemSaveLoadService : ISaveLoadService<string>
{
    private readonly string _directoryPath;

    public FileSystemSaveLoadService(string directoryPath)
    {
        if (string.IsNullOrWhiteSpace(directoryPath))
        {
            throw new ArgumentException("The save directory path cannot be null or empty.", nameof(directoryPath));
        }

        _directoryPath = directoryPath;
    }

    public void SaveData(string data, string identifier)
    {
        ArgumentNullException.ThrowIfNull(data);
        string filePath = GetFilePath(identifier);

        EnsureDirectoryExists();
        File.WriteAllText(filePath, data, Encoding.UTF8);
    }

    public string LoadData(string identifier)
    {
        string filePath = GetFilePath(identifier);

        EnsureDirectoryExists();

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("The requested save file was not found.", filePath);
        }

        return File.ReadAllText(filePath, Encoding.UTF8);
    }

    private string GetFilePath(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier))
        {
            throw new ArgumentException("The file identifier cannot be null or empty.", nameof(identifier));
        }

        return Path.Combine(_directoryPath, identifier);
    }

    private void EnsureDirectoryExists()
    {
        if (!Directory.Exists(_directoryPath))
        {
            Directory.CreateDirectory(_directoryPath);
        }
    }
}
