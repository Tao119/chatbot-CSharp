using MedicalChatBot.Domain.Common;

namespace MedicalChatBot.Domain.Entities;

public class ChatRoom : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string PatientId { get; set; } = string.Empty; // 患者ID
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}