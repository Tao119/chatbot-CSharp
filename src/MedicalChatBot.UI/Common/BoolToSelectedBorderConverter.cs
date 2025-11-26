using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace MedicalChatBot.UI.Common;

public class BoolToSelectedBorderConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isSelected && isSelected)
        {
            // Selected room border - primary color
            return new SolidColorBrush(Color.Parse("#4A90E2"));
        }
        // Default border
        return new SolidColorBrush(Color.Parse("#E1E4E8"));
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
