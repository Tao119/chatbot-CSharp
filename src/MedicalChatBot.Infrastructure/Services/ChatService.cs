using System.Linq;
using Microsoft.Extensions.Logging;
using MedicalChatBot.Application.Common.Interfaces;
using MedicalChatBot.Domain.Entities;
using MedicalChatBot.Domain.Enums;

namespace MedicalChatBot.Infrastructure.Services;

public class ChatService : IChatService
{
    private readonly IChatRoomRepository _chatRoomRepository;
    private readonly IChatMessageRepository _chatMessageRepository;
    private readonly ILLMOrchestratorService _llmOrchestrator;
    private readonly ILogger<ChatService> _logger;

    public ChatService(
        IChatRoomRepository chatRoomRepository,
        IChatMessageRepository chatMessageRepository,
        ILLMOrchestratorService llmOrchestrator,
        ILogger<ChatService> logger)
    {
        _chatRoomRepository = chatRoomRepository;
        _chatMessageRepository = chatMessageRepository;
        _llmOrchestrator = llmOrchestrator;
        _logger = logger;
    }

    public async Task<ChatRoom> CreateChatRoomAsync(Guid userId, string name, string patientId = "")
    {
        _logger.LogInformation("Creating chat room for user {UserId} with name {Name} and patient {PatientId}", userId, name, patientId);

        var chatRoom = new ChatRoom
        {
            Id = Guid.NewGuid(),
            Name = name,
            UserId = userId,
            PatientId = patientId,
            IsActive = true
        };

        return await _chatRoomRepository.AddAsync(chatRoom);
    }

    public async Task<ChatRoom?> GetChatRoomAsync(Guid chatRoomId)
    {
        return await _chatRoomRepository.GetWithMessagesAsync(chatRoomId);
    }

    public async Task<IEnumerable<ChatRoom>> GetUserChatRoomsAsync(Guid userId)
    {
        return await _chatRoomRepository.GetByUserIdAsync(userId);
    }

    public async Task<ChatMessage> SendMessageAsync(Guid chatRoomId, Guid userId, string content, MessageType type = MessageType.User)
    {
        _logger.LogInformation("Sending message to chat room {ChatRoomId} from user {UserId}", chatRoomId, userId);

        var message = new ChatMessage
        {
            Id = Guid.NewGuid(),
            ChatRoomId = chatRoomId,
            UserId = userId,
            Content = content,
            Type = type,
            TokensUsed = 0 // Will be updated when processing AI response
        };

        return await _chatMessageRepository.AddAsync(message);
    }

    public async Task<IEnumerable<ChatMessage>> GetChatHistoryAsync(Guid chatRoomId, int count = 50)
    {
        return await _chatMessageRepository.GetRecentMessagesAsync(chatRoomId, count);
    }

    public async Task<string> ProcessAIResponseAsync(Guid chatRoomId, string userMessage)
    {
        _logger.LogInformation("Processing AI response for chat room {ChatRoomId}", chatRoomId);

        // For now, return a simple mock response
        // This will be replaced with actual LLM integration in task 3.1
        var aiResponse = $"ご質問ありがとうございます。「{userMessage}」について承知しました。これは医療AIアシスタントからのモック応答です。医療に関するご質問にお答えいたします。どのようなことでお困りでしょうか？";

        // Create AI response message
        var aiMessage = new ChatMessage
        {
            Id = Guid.NewGuid(),
            ChatRoomId = chatRoomId,
            UserId = Guid.Empty, // System user for AI responses
            Content = aiResponse,
            Type = MessageType.Assistant,
            TokensUsed = aiResponse.Length / 4 // Rough token estimation
        };

        await _chatMessageRepository.AddAsync(aiMessage);

        return aiResponse;
    }

    public async Task<string> GenerateChatTitleAsync(Guid chatRoomId, string firstMessage)
    {
        _logger.LogInformation("Generating chat title for chat room {ChatRoomId}", chatRoomId);

        string title;
        try
        {
            // Detect language
            var containsJapanese = firstMessage.Any(c => 
                (c >= 0x3040 && c <= 0x309F) || 
                (c >= 0x30A0 && c <= 0x30FF) || 
                (c >= 0x4E00 && c <= 0x9FAF));

            var prompt = containsJapanese
                ? $"以下のメッセージから、3-5単語の簡潔なタイトルを生成してください。タイトルのみを返してください（20文字以内）：\n\n{firstMessage}"
                : $"Generate a concise 3-5 word title for this message. Return only the title (max 20 characters):\n\n{firstMessage}";
            
            title = await _llmOrchestrator.GenerateResponseAsync(prompt, LLMProvider.OpenAI);
            
            // Clean up the title
            title = title.Trim().Trim('"', '「', '」', '『', '』', '\'', '.', '。');
            
            if (title.Length > 20)
            {
                title = title.Substring(0, 17) + "...";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating chat title with LLM, using fallback");
            title = GenerateTitleFromMessage(firstMessage);
        }

        var chatRoom = await _chatRoomRepository.GetByIdAsync(chatRoomId);
        if (chatRoom != null)
        {
            chatRoom.Name = title;
            await _chatRoomRepository.UpdateAsync(chatRoom);
        }

        return title;
    }

    private string GenerateTitleFromMessage(string message)
    {
        // Fallback: Simple title generation logic
        var words = message.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        
        if (words.Length == 0)
            return "New Chat";
        
        // Take first 5 words or less
        var titleWords = words.Take(5).ToArray();
        var title = string.Join(" ", titleWords);
        
        // Limit to 30 characters
        if (title.Length > 30)
        {
            title = title.Substring(0, 27) + "...";
        }
        
        return title;
    }

    public async Task DeleteChatRoomAsync(Guid chatRoomId)
    {
        _logger.LogInformation("Deleting chat room {ChatRoomId}", chatRoomId);

        var chatRoom = await _chatRoomRepository.GetByIdAsync(chatRoomId);
        if (chatRoom != null)
        {
            chatRoom.IsActive = false;
            await _chatRoomRepository.UpdateAsync(chatRoom);
        }
    }

    public async IAsyncEnumerable<string> ProcessAIResponseStreamAsync(Guid chatRoomId, Guid messageId, string userMessage)
    {
        _logger.LogInformation("Processing streaming AI response for chat room {ChatRoomId}", chatRoomId);

        var fullResponse = "";
        var chunkCount = 0;
        
        await foreach (var chunk in _llmOrchestrator.GenerateResponseStreamAsync(userMessage, LLMProvider.OpenAI))
        {
            chunkCount++;
            fullResponse += chunk;
            _logger.LogDebug("Received chunk {ChunkCount}: {Chunk}", chunkCount, chunk);
            yield return chunk;
        }

        _logger.LogInformation("Streaming completed. Total chunks: {ChunkCount}, Total length: {Length}", chunkCount, fullResponse.Length);

        // Save the complete AI message to database
        var aiMessage = new ChatMessage
        {
            Id = messageId,
            ChatRoomId = chatRoomId,
            UserId = Guid.Empty, // System user for AI responses
            Content = fullResponse,
            Type = MessageType.Assistant,
            TokensUsed = await _llmOrchestrator.EstimateTokenUsageAsync(fullResponse)
        };

        await _chatMessageRepository.AddAsync(aiMessage);
        _logger.LogInformation("AI message saved to database with ID {MessageId}", messageId);
    }

    public async Task<IEnumerable<ChatMessage>> SearchMessagesAsync(string searchTerm, Guid? chatRoomId = null)
    {
        _logger.LogInformation("Searching messages with term: {SearchTerm}", searchTerm);
        return await _chatMessageRepository.SearchMessagesAsync(searchTerm, chatRoomId);
    }
}