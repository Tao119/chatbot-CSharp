using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace MedicalChatBot.UI.Common;

public class EmptyToItalicConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string str && string.IsNullOrEmpty(str))
        {
            return FontStyle.Italic;
        }
        return FontStyle.Normal;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
