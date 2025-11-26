using System;
using System.Globalization;
using Avalonia.Data.Converters;
using MedicalChatBot.Domain.Enums;

namespace MedicalChatBot.UI.Common;

public class MessageTypeToAssistantVisibilityConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is MessageType messageType)
        {
            return messageType == MessageType.Assistant || messageType == MessageType.System;
        }
        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
