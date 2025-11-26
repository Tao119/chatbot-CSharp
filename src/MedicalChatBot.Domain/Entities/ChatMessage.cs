using MedicalChatBot.Domain.Common;
using MedicalChatBot.Domain.Enums;

namespace MedicalChatBot.Domain.Entities;

public class ChatMessage : BaseEntity
{
    public Guid ChatRoomId { get; set; }
    public Guid UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public MessageType Type { get; set; } = MessageType.User;
    public int TokensUsed { get; set; } = 0;

    // Navigation properties
    public ChatRoom ChatRoom { get; set; } = null!;
}