using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using WpfFiler.Models;
using WpfFiler.Services;

namespace WpfFiler.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private PaneViewModel _activePane;
    private string _statusText = "準備完了";
    private readonly FileOperationService _fileOp = new();
    private readonly ArchiveService _archive = new();
    private readonly SearchService _search = new();

    public PaneViewModel LeftPane { get; } = new("C:\\");
    public PaneViewModel RightPane { get; } = new("C:\\");

    public PaneViewModel ActivePane
    {
        get => _activePane;
        set { _activePane = value; OnPropertyChanged(); }
    }

    public PaneViewModel InactivePane => ActivePane == LeftPane ? RightPane : LeftPane;

    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    public ICommand CopyCommand { get; }
    public ICommand MoveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand NewFolderCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand CompressCommand { get; }
    public ICommand ExtractCommand { get; }

    public MainViewModel()
    {
        _activePane = LeftPane;
        CopyCommand = new RelayCommand(_ => ExecuteCopy());
        MoveCommand = new RelayCommand(_ => ExecuteMove());
        DeleteCommand = new RelayCommand(_ => ExecuteDelete(), _ => ActivePane.SelectedItem != null);
        NewFolderCommand = new RelayCommand(_ => ExecuteNewFolder());
        SearchCommand = new RelayCommand(p => ExecuteSearch(p as string ?? ""));
        CompressCommand = new RelayCommand(_ => ExecuteCompress(), _ => ActivePane.SelectedItem != null);
        ExtractCommand = new RelayCommand(_ => ExecuteExtract(),
            _ => ActivePane.SelectedItem?.Extension == ".zip");
    }

    private void ExecuteCopy()
    {
        var items = GetSelectedItems();
        if (items.Count == 0) return;
        var dest = InactivePane.CurrentPath;
        Task.Run(async () =>
        {
            foreach (var item in items)
            {
                try { await _fileOp.CopyAsync(item.FullPath, dest, null); }
                catch (Exception ex) { ShowError($"コピー失敗: {ex.Message}"); return; }
            }
            Application.Current.Dispatcher.Invoke(() =>
            {
                InactivePane.Refresh();
                StatusText = $"{items.Count} 件をコピーしました";
            });
        });
    }

    private void ExecuteMove()
    {
        var items = GetSelectedItems();
        if (items.Count == 0) return;
        var dest = InactivePane.CurrentPath;
        Task.Run(async () =>
        {
            foreach (var item in items)
            {
                try { await _fileOp.MoveAsync(item.FullPath, dest); }
                catch (Exception ex) { ShowError($"移動失敗: {ex.Message}"); return; }
            }
            Application.Current.Dispatcher.Invoke(() =>
            {
                ActivePane.Refresh();
                InactivePane.Refresh();
                StatusText = $"{items.Count} 件を移動しました";
            });
        });
    }

    private void ExecuteDelete()
    {
        var items = GetSelectedItems();
        if (items.Count == 0) return;
        var result = MessageBox.Show(
            $"{items.Count} 件を削除しますか？",
            "削除の確認", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result != MessageBoxResult.Yes) return;
        foreach (var item in items)
        {
            try { _fileOp.Delete(item.FullPath); }
            catch (Exception ex) { ShowError($"削除失敗: {ex.Message}"); return; }
        }
        ActivePane.Refresh();
        StatusText = $"{items.Count} 件を削除しました";
    }

    private void ExecuteNewFolder()
    {
        var name = Microsoft.VisualBasic.Interaction.InputBox("フォルダ名を入力", "新規フォルダ", "新しいフォルダ");
        if (string.IsNullOrWhiteSpace(name)) return;
        try
        {
            _fileOp.CreateDirectory(Path.Combine(ActivePane.CurrentPath, name));
            ActivePane.Refresh();
        }
        catch (Exception ex) { ShowError($"フォルダ作成失敗: {ex.Message}"); }
    }

    private void ExecuteSearch(string pattern)
    {
        if (string.IsNullOrWhiteSpace(pattern)) return;
        var results = _search.Search(ActivePane.CurrentPath, pattern);
        StatusText = $"検索結果: {results.Count} 件";
    }

    private void ExecuteCompress()
    {
        var items = GetSelectedItems();
        if (items.Count == 0) return;
        var zipPath = Path.Combine(ActivePane.CurrentPath, "archive.zip");
        Task.Run(async () =>
        {
            try { await _archive.CompressAsync(items.Select(i => i.FullPath), zipPath); }
            catch (Exception ex) { ShowError($"圧縮失敗: {ex.Message}"); return; }
            Application.Current.Dispatcher.Invoke(() =>
            {
                ActivePane.Refresh();
                StatusText = "圧縮完了";
            });
        });
    }

    private void ExecuteExtract()
    {
        var item = ActivePane.SelectedItem;
        if (item == null) return;
        var dest = Path.Combine(ActivePane.CurrentPath, Path.GetFileNameWithoutExtension(item.Name));
        Task.Run(async () =>
        {
            try { await _archive.ExtractAsync(item.FullPath, dest); }
            catch (Exception ex) { ShowError($"展開失敗: {ex.Message}"); return; }
            Application.Current.Dispatcher.Invoke(() =>
            {
                ActivePane.Refresh();
                StatusText = "展開完了";
            });
        });
    }

    private List<FileSystemItem> GetSelectedItems()
    {
        var items = ActivePane.SelectedItems.ToList();
        if (items.Count == 0 && ActivePane.SelectedItem != null)
            items.Add(ActivePane.SelectedItem);
        return items;
    }

    private static void ShowError(string msg) =>
        Application.Current.Dispatcher.Invoke(() =>
            MessageBox.Show(msg, "エラー", MessageBoxButton.OK, MessageBoxImage.Error));

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
