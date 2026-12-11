using System.Globalization;

namespace ShoppingList.Converters;

/// <summary>Преобразует строку "#RRGGBB" из ViewModel в Color для XAML.</summary>
public class HexColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string hex && !string.IsNullOrWhiteSpace(hex))
        {
            return Color.FromArgb(hex);
        }
        return Colors.Gray;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
