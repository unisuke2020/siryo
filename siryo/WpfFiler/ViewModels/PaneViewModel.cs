using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WpfFiler.Models;

namespace WpfFiler.ViewModels;

public enum ViewMode { List, Thumbnail }

public class PaneViewModel : INotifyPropertyChanged
{
    private string _currentPath = "";
    private FileSystemItem? _selectedItem;
    private ViewMode _viewMode = ViewMode.List;
    private readonly List<string> _history = [];
    private int _historyIndex = -1;

    public ObservableCollection<FileSystemItem> Items { get; } = [];
    public ObservableCollection<FileSystemItem> SelectedItems { get; } = [];

    public string CurrentPath
    {
        get => _currentPath;
        private set { _currentPath = value; OnPropertyChanged(); }
    }

    public FileSystemItem? SelectedItem
    {
        get => _selectedItem;
        set { _selectedItem = value; OnPropertyChanged(); }
    }

    public ViewMode ViewMode
    {
        get => _viewMode;
        set { _viewMode = value; OnPropertyChanged(); }
    }

    public ICommand NavigateCommand { get; }
    public ICommand GoUpCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand ToggleViewModeCommand { get; }

    public PaneViewModel(string initialPath = "C:\\")
    {
        NavigateCommand = new RelayCommand(p => NavigateTo(p as string ?? ""));
        GoUpCommand = new RelayCommand(_ => GoUp(), _ => CanGoUp());
        RefreshCommand = new RelayCommand(_ => Refresh());
        ToggleViewModeCommand = new RelayCommand(_ =>
            ViewMode = ViewMode == ViewMode.List ? ViewMode.Thumbnail : ViewMode.List);

        NavigateTo(initialPath);
    }

    public void NavigateTo(string path)
    {
        if (!Directory.Exists(path)) return;
        CurrentPath = path;
        if (_historyIndex < 0 || _history[_historyIndex] != path)
        {
            _history.RemoveRange(_historyIndex + 1, _history.Count - _historyIndex - 1);
            _history.Add(path);
            _historyIndex = _history.Count - 1;
        }
        LoadItems();
    }

    public void GoUp()
    {
        var parent = Directory.GetParent(CurrentPath)?.FullName;
        if (parent != null) NavigateTo(parent);
    }

    public bool CanGoUp() => Directory.GetParent(CurrentPath) != null;

    public void Refresh() => LoadItems();

    private void LoadItems()
    {
        Items.Clear();
        try
        {
            foreach (var dir in Directory.GetDirectories(CurrentPath).OrderBy(d => d))
                Items.Add(FileSystemItem.FromDirectoryInfo(new DirectoryInfo(dir)));
            foreach (var file in Directory.GetFiles(CurrentPath).OrderBy(f => f))
                Items.Add(FileSystemItem.FromFileInfo(new FileInfo(file)));
        }
        catch (UnauthorizedAccessException) { }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
