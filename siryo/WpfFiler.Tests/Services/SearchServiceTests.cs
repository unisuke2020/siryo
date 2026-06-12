using WpfFiler.Services;

namespace WpfFiler.Tests.Services;

public class SearchServiceTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    private readonly SearchService _sut = new();

    public SearchServiceTests()
    {
        Directory.CreateDirectory(_tempDir);
        File.WriteAllText(Path.Combine(_tempDir, "foo.txt"), "");
        File.WriteAllText(Path.Combine(_tempDir, "bar.cs"), "");
        File.WriteAllText(Path.Combine(_tempDir, "baz.txt"), "");
    }

    public void Dispose() => Directory.Delete(_tempDir, recursive: true);

    [Fact]
    public void Search_ByPattern_ReturnsMatchingFiles()
    {
        var results = _sut.Search(_tempDir, "*.txt");
        Assert.Equal(2, results.Count);
        Assert.All(results, r => Assert.EndsWith(".txt", r.Name));
    }

    [Fact]
    public void Search_ByName_ReturnsMatchingFile()
    {
        var results = _sut.Search(_tempDir, "foo*");
        Assert.Single(results);
        Assert.Equal("foo.txt", results[0].Name);
    }
}
