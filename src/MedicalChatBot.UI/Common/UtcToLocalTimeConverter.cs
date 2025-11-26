using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace MedicalChatBot.UI.Common;

public class UtcToLocalTimeConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateTime dateTime)
        {
            // Convert UTC to local time (Japan Standard Time)
            var localTime = dateTime.Kind == DateTimeKind.Utc 
                ? dateTime.ToLocalTime() 
                : dateTime;

            // Format based on parameter
            var format = parameter as string ?? "MM/dd HH:mm";
            return localTime.ToString(format);
        }
        return value?.ToString();
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
