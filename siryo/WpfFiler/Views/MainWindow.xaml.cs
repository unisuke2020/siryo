using System.Windows;
using System.Windows.Input;
using WpfFiler.ViewModels;

namespace WpfFiler.Views;

public partial class MainWindow : Window
{
    private MainViewModel Vm => (MainViewModel)DataContext;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }

    private void LeftPane_Focused(object? sender, EventArgs e) => Vm.ActivePane = Vm.LeftPane;
    private void RightPane_Focused(object? sender, EventArgs e) => Vm.ActivePane = Vm.RightPane;

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.F5 when !e.IsRepeat:
                if (Keyboard.Modifiers == ModifierKeys.None)
                    Vm.CopyCommand.Execute(null);
                break;
            case Key.F6:
                Vm.ActivePane.ToggleViewModeCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.F7:
                Vm.NewFolderCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.Tab:
                Vm.ActivePane = Vm.ActivePane == Vm.LeftPane ? Vm.RightPane : Vm.LeftPane;
                e.Handled = true;
                break;
            case Key.F when Keyboard.Modifiers == ModifierKeys.Control:
                var pattern = Microsoft.VisualBasic.Interaction.InputBox("検索パターン（例: *.txt）", "ファイル検索", "*");
                Vm.SearchCommand.Execute(pattern);
                e.Handled = true;
                break;
        }
    }
}
