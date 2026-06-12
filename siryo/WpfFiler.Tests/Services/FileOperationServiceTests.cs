using WpfFiler.Services;

namespace WpfFiler.Tests.Services;

public class FileOperationServiceTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    private readonly FileOperationService _sut = new();

    public FileOperationServiceTests() => Directory.CreateDirectory(_tempDir);

    public void Dispose() => Directory.Delete(_tempDir, recursive: true);

    [Fact]
    public async Task CopyFile_CopiesFileToDestination()
    {
        var src = Path.Combine(_tempDir, "a.txt");
        var destDir = Path.Combine(_tempDir, "dest");
        Directory.CreateDirectory(destDir);
        await File.WriteAllTextAsync(src, "hello");

        await _sut.CopyAsync(src, destDir, null);

        Assert.True(File.Exists(Path.Combine(destDir, "a.txt")));
        Assert.Equal("hello", await File.ReadAllTextAsync(Path.Combine(destDir, "a.txt")));
    }

    [Fact]
    public async Task MoveFile_MovesFileToDestination()
    {
        var src = Path.Combine(_tempDir, "b.txt");
        var destDir = Path.Combine(_tempDir, "dest2");
        Directory.CreateDirectory(destDir);
        await File.WriteAllTextAsync(src, "world");

        await _sut.MoveAsync(src, destDir);

        Assert.False(File.Exists(src));
        Assert.True(File.Exists(Path.Combine(destDir, "b.txt")));
    }

    [Fact]
    public void DeleteFile_RemovesFile()
    {
        var path = Path.Combine(_tempDir, "c.txt");
        File.WriteAllText(path, "delete me");

        _sut.Delete(path);

        Assert.False(File.Exists(path));
    }

    [Fact]
    public void Rename_RenamesFile()
    {
        var path = Path.Combine(_tempDir, "old.txt");
        File.WriteAllText(path, "");

        _sut.Rename(path, "new.txt");

        Assert.False(File.Exists(path));
        Assert.True(File.Exists(Path.Combine(_tempDir, "new.txt")));
    }

    [Fact]
    public void CreateDirectory_CreatesFolder()
    {
        var dir = Path.Combine(_tempDir, "newfolder");

        _sut.CreateDirectory(dir);

        Assert.True(Directory.Exists(dir));
    }
}
