using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace MedicalChatBot.UI.Common;

public class BoolToSelectedBorderThicknessConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isSelected && isSelected)
        {
            // Selected room - thicker border
            return new Thickness(2);
        }
        // Default border
        return new Thickness(1);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
