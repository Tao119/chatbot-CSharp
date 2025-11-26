using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using MedicalChatBot.Domain.Enums;

namespace MedicalChatBot.UI.Common;

public class MessageTypeToBackgroundConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is MessageType messageType)
        {
            return messageType switch
            {
                MessageType.User => new SolidColorBrush(Color.Parse("#007ACC")), // Blue for user messages
                MessageType.Assistant => new SolidColorBrush(Color.Parse("#28A745")), // Green for AI messages
                MessageType.System => new SolidColorBrush(Color.Parse("#6C757D")), // Gray for system messages
                _ => new SolidColorBrush(Color.Parse("#6C757D"))
            };
        }
        return new SolidColorBrush(Color.Parse("#6C757D"));
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}