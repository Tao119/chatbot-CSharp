using MedicalChatBot.Domain.Common;

namespace MedicalChatBot.Domain.Entities;

public class DocumentChunk : BaseEntity
{
    public Guid DocumentId { get; set; }
    public string Content { get; set; } = string.Empty;
    public int ChunkIndex { get; set; }
    public string VectorId { get; set; } = string.Empty; // Qdrant vector ID

    // Navigation properties
    public Document Document { get; set; } = null!;
}