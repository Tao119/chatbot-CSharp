using MedicalChatBot.Domain.Common;
using MedicalChatBot.Domain.Enums;

namespace MedicalChatBot.Domain.Entities;

public class Document : BaseEntity
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public Guid HospitalId { get; set; }
    public Guid UploadedByUserId { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Uploaded;

    // Navigation properties
    public Hospital Hospital { get; set; } = null!;
    public User UploadedBy { get; set; } = null!;
    public ICollection<DocumentChunk> Chunks { get; set; } = new List<DocumentChunk>();
}