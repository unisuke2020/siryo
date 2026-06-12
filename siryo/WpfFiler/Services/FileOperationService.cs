using System.IO;

namespace WpfFiler.Services;

public class FileOperationService
{
    public async Task CopyAsync(string sourcePath, string destDir, IProgress<int>? progress)
    {
        var destPath = Path.Combine(destDir, Path.GetFileName(sourcePath));
        if (Directory.Exists(sourcePath))
        {
            CopyDirectory(sourcePath, destPath);
        }
        else
        {
            await using var src = File.OpenRead(sourcePath);
            await using var dst = File.Create(destPath);
            var buffer = new byte[81920];
            long total = src.Length;
            long copied = 0;
            int read;
            while ((read = await src.ReadAsync(buffer)) > 0)
            {
                await dst.WriteAsync(buffer.AsMemory(0, read));
                copied += read;
                progress?.Report((int)(copied * 100 / total));
            }
        }
    }

    public async Task MoveAsync(string sourcePath, string destDir)
    {
        var destPath = Path.Combine(destDir, Path.GetFileName(sourcePath));
        if (Directory.Exists(sourcePath))
            Directory.Move(sourcePath, destPath);
        else
            File.Move(sourcePath, destPath);
        await Task.CompletedTask;
    }

    public void Delete(string path)
    {
        if (Directory.Exists(path))
            Directory.Delete(path, recursive: true);
        else
            File.Delete(path);
    }

    public void Rename(string path, string newName)
    {
        var dir = Path.GetDirectoryName(path)!;
        var newPath = Path.Combine(dir, newName);
        if (Directory.Exists(path))
            Directory.Move(path, newPath);
        else
            File.Move(path, newPath);
    }

    public void CreateDirectory(string path) => Directory.CreateDirectory(path);

    private static void CopyDirectory(string src, string dst)
    {
        Directory.CreateDirectory(dst);
        foreach (var file in Directory.GetFiles(src))
            File.Copy(file, Path.Combine(dst, Path.GetFileName(file)));
        foreach (var dir in Directory.GetDirectories(src))
            CopyDirectory(dir, Path.Combine(dst, Path.GetFileName(dir)));
    }
}
