using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfFiler.Models;
using WpfFiler.Services;
using WpfFiler.ViewModels;

namespace WpfFiler.Views;

public partial class PaneView : UserControl
{
    private PaneViewModel? Vm => DataContext as PaneViewModel;

    public PaneView() => InitializeComponent();

    public event EventHandler? PaneFocused;

    private void Pane_GotFocus(object sender, RoutedEventArgs e) => PaneFocused?.Invoke(this, e);

    private void AddressBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            Vm?.NavigateTo(AddressBox.Text);
    }

    private void FileList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (Vm?.SelectedItem is FileSystemItem item)
            OpenItem(item);
    }

    private void FileList_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Vm?.SelectedItem is FileSystemItem item)
            OpenItem(item);
        else if (e.Key == Key.Back)
            Vm?.GoUp();
        else if (e.Key == Key.F2 && Vm?.SelectedItem != null)
            StartRename();
    }

    private void Thumbnail_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is FileSystemItem item)
        {
            if (Vm != null) Vm.SelectedItem = item;
            if (e.ClickCount == 2) OpenItem(item);
        }
    }

    private void OpenItem(FileSystemItem item)
    {
        if (item.IsDirectory)
            Vm?.NavigateTo(item.FullPath);
        else
        {
            try
            {
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(item.FullPath) { UseShellExecute = true });
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "エラー"); }
        }
    }

    private void StartRename()
    {
        var item = Vm?.SelectedItem;
        if (item == null) return;
        var newName = Microsoft.VisualBasic.Interaction.InputBox("新しい名前", "リネーム", item.Name);
        if (!string.IsNullOrWhiteSpace(newName) && newName != item.Name)
        {
            try
            {
                new FileOperationService().Rename(item.FullPath, newName);
                Vm?.Refresh();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "エラー"); }
        }
    }
}
