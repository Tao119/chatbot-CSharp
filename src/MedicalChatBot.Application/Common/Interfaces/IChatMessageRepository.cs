using MedicalChatBot.Domain.Entities;

namespace MedicalChatBot.Application.Common.Interfaces;

public interface IChatMessageRepository : IRepository<ChatMessage>
{
    Task<IEnumerable<ChatMessage>> GetByChatRoomIdAsync(Guid chatRoomId);
    Task<IEnumerable<ChatMessage>> GetRecentMessagesAsync(Guid chatRoomId, int count = 50);
    Task<IEnumerable<ChatMessage>> SearchMessagesAsync(string searchTerm, Guid? chatRoomId = null);
}