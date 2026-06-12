using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace WpfFiler.Services;

public class ArchiveService
{
    public async Task CompressAsync(IEnumerable<string> sourcePaths, string zipPath)
    {
        await Task.Run(() =>
        {
            using var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create);
            foreach (var path in sourcePaths)
            {
                if (File.Exists(path))
                    zip.CreateEntryFromFile(path, Path.GetFileName(path));
                else if (Directory.Exists(path))
                    AddDirectory(zip, path, Path.GetFileName(path));
            }
        });
    }

    public async Task ExtractAsync(string zipPath, string destDir)
    {
        await Task.Run(() => ZipFile.ExtractToDirectory(zipPath, destDir, overwriteFiles: true));
    }

    private static void AddDirectory(ZipArchive zip, string dir, string entryRoot)
    {
        foreach (var file in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
        {
            var relative = Path.Combine(entryRoot, Path.GetRelativePath(dir, file));
            zip.CreateEntryFromFile(file, relative);
        }
    }
}
