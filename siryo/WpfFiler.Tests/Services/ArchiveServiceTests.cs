using System.IO.Compression;
using WpfFiler.Services;

namespace WpfFiler.Tests.Services;

public class ArchiveServiceTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    private readonly ArchiveService _sut = new();

    public ArchiveServiceTests()
    {
        Directory.CreateDirectory(_tempDir);
        File.WriteAllText(Path.Combine(_tempDir, "a.txt"), "hello");
    }

    public void Dispose() => Directory.Delete(_tempDir, recursive: true);

    [Fact]
    public async Task Compress_CreatesZipFile()
    {
        var zipPath = Path.Combine(_tempDir, "out.zip");
        var srcFile = Path.Combine(_tempDir, "a.txt");

        await _sut.CompressAsync([srcFile], zipPath);

        Assert.True(File.Exists(zipPath));
        using var zip = ZipFile.OpenRead(zipPath);
        Assert.Single(zip.Entries);
        Assert.Equal("a.txt", zip.Entries[0].Name);
    }

    [Fact]
    public async Task Extract_ExtractsZipToDirectory()
    {
        var srcDir = Path.Combine(_tempDir, "src");
        Directory.CreateDirectory(srcDir);
        File.WriteAllText(Path.Combine(srcDir, "a.txt"), "hello");
        var zipPath = Path.Combine(_tempDir, "test.zip");
        ZipFile.CreateFromDirectory(srcDir, zipPath);
        var extractDir = Path.Combine(_tempDir, "extracted");

        await _sut.ExtractAsync(zipPath, extractDir);

        Assert.True(Directory.Exists(extractDir));
        Assert.True(File.Exists(Path.Combine(extractDir, "a.txt")));
    }
}
