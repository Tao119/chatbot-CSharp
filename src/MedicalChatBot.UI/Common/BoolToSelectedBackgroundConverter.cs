using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace MedicalChatBot.UI.Common;

public class BoolToSelectedBackgroundConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isSelected && isSelected)
        {
            // Selected room background
            return new SolidColorBrush(Color.Parse("#E8F4FD"));
        }
        // Default transparent background
        return new SolidColorBrush(Colors.Transparent);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
