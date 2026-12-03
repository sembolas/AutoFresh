using System.Globalization;
using System.Windows.Data;
using Automoyka.Core.Enums;

namespace Automoyka.App.Converters;

/// <summary>Отображение статуса записи по-русски.</summary>
public class BookingStatusConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is BookingStatus status
            ? status switch
            {
                BookingStatus.Planned => "Запланирована",
                BookingStatus.Completed => "Выполнена",
                BookingStatus.Cancelled => "Отменена",
                _ => status.ToString()
            }
            : string.Empty;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
