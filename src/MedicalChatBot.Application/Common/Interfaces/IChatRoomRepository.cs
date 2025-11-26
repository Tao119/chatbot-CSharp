using MedicalChatBot.Domain.Entities;

namespace MedicalChatBot.Application.Common.Interfaces;

public interface IChatRoomRepository : IRepository<ChatRoom>
{
    Task<IEnumerable<ChatRoom>> GetByUserIdAsync(Guid userId);
    Task<ChatRoom?> GetWithMessagesAsync(Guid id);
    Task<ChatRoom?> GetActiveRoomByUserIdAsync(Guid userId);
}