using System.IO;
using WpfFiler.Models;

namespace WpfFiler.Services;

public class SearchService
{
    public List<FileSystemItem> Search(string directory, string pattern)
    {
        var results = new List<FileSystemItem>();
        try
        {
            foreach (var file in Directory.EnumerateFiles(directory, pattern, SearchOption.TopDirectoryOnly))
                results.Add(FileSystemItem.FromFileInfo(new FileInfo(file)));
            foreach (var dir in Directory.EnumerateDirectories(directory, pattern, SearchOption.TopDirectoryOnly))
                results.Add(FileSystemItem.FromDirectoryInfo(new DirectoryInfo(dir)));
        }
        catch (UnauthorizedAccessException) { }
        return results;
    }
}
