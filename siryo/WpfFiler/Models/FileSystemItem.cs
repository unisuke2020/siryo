using System.IO;
using System.Windows.Media;

namespace WpfFiler.Models;

public class FileSystemItem
{
    public string Name { get; init; } = "";
    public string FullPath { get; init; } = "";
    public long Size { get; init; }
    public DateTime LastModified { get; init; }
    public bool IsDirectory { get; init; }
    public string Extension { get; init; } = "";
    public ImageSource? Thumbnail { get; set; }

    public string DisplaySize => IsDirectory
        ? "<DIR>"
        : Size switch
        {
            >= 1_073_741_824 => $"{Size / 1_073_741_824.0:F1} GB",
            >= 1_048_576 => $"{Size / 1_048_576.0:F1} MB",
            >= 1_024 => $"{Size / 1_024.0:F1} KB",
            _ => $"{Size} B"
        };

    public static FileSystemItem FromFileInfo(FileInfo fi) => new()
    {
        Name = fi.Name,
        FullPath = fi.FullName,
        Size = fi.Length,
        LastModified = fi.LastWriteTime,
        IsDirectory = false,
        Extension = fi.Extension.ToLower()
    };

    public static FileSystemItem FromDirectoryInfo(DirectoryInfo di) => new()
    {
        Name = di.Name,
        FullPath = di.FullName,
        LastModified = di.LastWriteTime,
        IsDirectory = true
    };
}
