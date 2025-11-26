using MedicalChatBot.Domain.Entities;
using MedicalChatBot.Domain.Enums;

namespace MedicalChatBot.Application.Common.Interfaces;

public interface IChatService
{
    Task<ChatRoom> CreateChatRoomAsync(Guid userId, string name, string patientId = "");
    Task<ChatRoom?> GetChatRoomAsync(Guid chatRoomId);
    Task<IEnumerable<ChatRoom>> GetUserChatRoomsAsync(Guid userId);
    Task<ChatMessage> SendMessageAsync(Guid chatRoomId, Guid userId, string content, MessageType type = MessageType.User);
    Task<IEnumerable<ChatMessage>> GetChatHistoryAsync(Guid chatRoomId, int count = 50);
    Task<string> ProcessAIResponseAsync(Guid chatRoomId, string userMessage);
    IAsyncEnumerable<string> ProcessAIResponseStreamAsync(Guid chatRoomId, Guid messageId, string userMessage);
    Task<string> GenerateChatTitleAsync(Guid chatRoomId, string firstMessage);
    Task DeleteChatRoomAsync(Guid chatRoomId);
    Task<IEnumerable<ChatMessage>> SearchMessagesAsync(string searchTerm, Guid? chatRoomId = null);
}