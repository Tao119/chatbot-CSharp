using MedicalChatBot.Domain.Common;
using MedicalChatBot.Domain.Enums;

namespace MedicalChatBot.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Staff;
    public Guid HospitalId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }

    // Navigation properties
    public Hospital? Hospital { get; set; }
    // public ICollection<ChatRoom> ChatRooms { get; set; } = new List<ChatRoom>();
    // public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}