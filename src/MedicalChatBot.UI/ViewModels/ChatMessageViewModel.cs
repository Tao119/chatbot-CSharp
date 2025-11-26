using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MedicalChatBot.Domain.Entities;
using MedicalChatBot.Domain.Enums;

namespace MedicalChatBot.UI.ViewModels;

public class ChatMessageViewModel : INotifyPropertyChanged
{
    private string _content = string.Empty;
    
    public ChatMessageViewModel(ChatMessage message)
    {
        Id = message.Id;
        ChatRoomId = message.ChatRoomId;
        UserId = message.UserId;
        Content = message.Content;
        Type = message.Type;
        TokensUsed = message.TokensUsed;
        CreatedAt = message.CreatedAt;
        UpdatedAt = message.UpdatedAt;
    }
    
    public Guid Id { get; }
    public Guid ChatRoomId { get; }
    public Guid UserId { get; }
    public MessageType Type { get; }
    public int TokensUsed { get; set; }
    public DateTime CreatedAt { get; }
    public DateTime UpdatedAt { get; set; }
    
    public string Content
    {
        get => _content;
        set
        {
            if (_content != value)
            {
                _content = value;
                OnPropertyChanged();
            }
        }
    }
    
    public event PropertyChangedEventHandler? PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
