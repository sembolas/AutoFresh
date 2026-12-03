using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Automoyka.App.Converters;

/// <summary>Видимость по null/не-null значению (обычно выбранная запись).</summary>
public class NullToVisibilityConverter : IValueConverter
{
    public bool Invert { get; init; }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var isNull = value is null;
        return (Invert ? !isNull : isNull) ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
