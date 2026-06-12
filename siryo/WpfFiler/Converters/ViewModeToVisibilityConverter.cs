using System.Globalization;
using System.Windows;
using System.Windows.Data;
using WpfFiler.ViewModels;

namespace WpfFiler.Converters;

public class ViewModeToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is ViewMode mode && parameter is string param)
            return mode.ToString() == param ? Visibility.Visible : Visibility.Collapsed;
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
