using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MedicalChatBot.Domain.Entities;

namespace MedicalChatBot.UI.ViewModels;

public class ChatRoomViewModel : INotifyPropertyChanged
{
    private bool _isSelected;
    
    public ChatRoomViewModel(ChatRoom chatRoom)
    {
        ChatRoom = chatRoom;
    }
    
    public ChatRoom ChatRoom { get; }
    
    public Guid Id => ChatRoom.Id;
    public string Name => ChatRoom.Name;
    public string PatientId => ChatRoom.PatientId;
    public DateTime UpdatedAt => ChatRoom.UpdatedAt;
    
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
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
