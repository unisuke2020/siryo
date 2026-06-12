using WpfFiler.ViewModels;

namespace WpfFiler.Tests.ViewModels;

public class PaneViewModelTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    private readonly PaneViewModel _sut;

    public PaneViewModelTests()
    {
        Directory.CreateDirectory(_tempDir);
        File.WriteAllText(Path.Combine(_tempDir, "a.txt"), "");
        Directory.CreateDirectory(Path.Combine(_tempDir, "sub"));
        _sut = new PaneViewModel(_tempDir);
    }

    public void Dispose() => Directory.Delete(_tempDir, recursive: true);

    [Fact]
    public void Constructor_LoadsItemsFromPath()
    {
        Assert.Equal(_tempDir, _sut.CurrentPath);
        Assert.Contains(_sut.Items, i => i.Name == "a.txt");
        Assert.Contains(_sut.Items, i => i.Name == "sub");
    }

    [Fact]
    public void NavigateTo_ChangesCurrentPath()
    {
        var subDir = Path.Combine(_tempDir, "sub");
        _sut.NavigateTo(subDir);
        Assert.Equal(subDir, _sut.CurrentPath);
    }

    [Fact]
    public void GoUp_NavigatesToParent()
    {
        var subDir = Path.Combine(_tempDir, "sub");
        _sut.NavigateTo(subDir);
        _sut.GoUp();
        Assert.Equal(_tempDir, _sut.CurrentPath);
    }

    [Fact]
    public void Refresh_ReloadsItems()
    {
        File.WriteAllText(Path.Combine(_tempDir, "b.txt"), "");
        _sut.Refresh();
        Assert.Contains(_sut.Items, i => i.Name == "b.txt");
    }
}
