using MedicalChatBot.Domain.Common;

namespace MedicalChatBot.Domain.Entities;

public class Hospital : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<User> Users { get; set; } = new List<User>();
    // public ICollection<Document> Documents { get; set; } = new List<Document>();
}