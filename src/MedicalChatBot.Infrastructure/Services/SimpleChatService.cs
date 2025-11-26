using Microsoft.Extensions.Logging;
using MedicalChatBot.Application.Common.Interfaces;
using MedicalChatBot.Domain.Entities;
using MedicalChatBot.Domain.Enums;

namespace MedicalChatBot.Infrastructure.Services;

public class SimpleChatService : IChatService
{
    private readonly ILogger<SimpleChatService> _logger;
    private readonly ILLMOrchestratorService _llmOrchestrator;
    private readonly List<ChatRoom> _chatRooms = new();
    private readonly List<ChatMessage> _chatMessages = new();

    public SimpleChatService(ILogger<SimpleChatService> logger, ILLMOrchestratorService llmOrchestrator)
    {
        _logger = logger;
        _llmOrchestrator = llmOrchestrator;
    }

    public Task<ChatRoom> CreateChatRoomAsync(Guid userId, string name, string patientId = "")
    {
        _logger.LogInformation("Creating chat room for user {UserId} with name {Name} and patient {PatientId}", userId, name, patientId);

        var chatRoom = new ChatRoom
        {
            Id = Guid.NewGuid(),
            Name = name,
            UserId = userId,
            PatientId = patientId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _chatRooms.Add(chatRoom);
        return Task.FromResult(chatRoom);
    }

    public Task<ChatRoom?> GetChatRoomAsync(Guid chatRoomId)
    {
        var chatRoom = _chatRooms.FirstOrDefault(cr => cr.Id == chatRoomId && cr.IsActive);
        return Task.FromResult(chatRoom);
    }

    public Task<IEnumerable<ChatRoom>> GetUserChatRoomsAsync(Guid userId)
    {
        var userChatRooms = _chatRooms
            .Where(cr => cr.UserId == userId && cr.IsActive)
            .OrderByDescending(cr => cr.UpdatedAt)
            .AsEnumerable();
        
        return Task.FromResult(userChatRooms);
    }

    public Task<ChatMessage> SendMessageAsync(Guid chatRoomId, Guid userId, string content, MessageType type = MessageType.User)
    {
        _logger.LogInformation("Sending message to chat room {ChatRoomId} from user {UserId}", chatRoomId, userId);

        var message = new ChatMessage
        {
            Id = Guid.NewGuid(),
            ChatRoomId = chatRoomId,
            UserId = userId,
            Content = content,
            Type = type,
            TokensUsed = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _chatMessages.Add(message);
        return Task.FromResult(message);
    }

    public Task<IEnumerable<ChatMessage>> GetChatHistoryAsync(Guid chatRoomId, int count = 50)
    {
        var messages = _chatMessages
            .Where(cm => cm.ChatRoomId == chatRoomId)
            .OrderBy(cm => cm.CreatedAt)
            .Take(count)
            .AsEnumerable();

        return Task.FromResult(messages);
    }

    public async Task<string> ProcessAIResponseAsync(Guid chatRoomId, string userMessage)
    {
        _logger.LogInformation("Processing AI response for chat room {ChatRoomId}", chatRoomId);

        try
        {
            // Generate AI response using LLM Orchestrator with OpenAI provider
            var aiResponse = await _llmOrchestrator.GenerateResponseAsync(userMessage, LLMProvider.OpenAI);
            var tokensUsed = await _llmOrchestrator.EstimateTokenUsageAsync(aiResponse);

            // Create AI response message
            var aiMessage = new ChatMessage
            {
                Id = Guid.NewGuid(),
                ChatRoomId = chatRoomId,
                UserId = Guid.Empty, // System user for AI responses
                Content = aiResponse,
                Type = MessageType.Assistant,
                TokensUsed = tokensUsed,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _chatMessages.Add(aiMessage);
            return aiResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing AI response for chat room {ChatRoomId}", chatRoomId);
            
            // Fallback response
            var fallbackResponse = "I apologize, but I'm having trouble processing your request right now. Please try again later or consult with a healthcare professional.";
            
            var fallbackMessage = new ChatMessage
            {
                Id = Guid.NewGuid(),
                ChatRoomId = chatRoomId,
                UserId = Guid.Empty,
                Content = fallbackResponse,
                Type = MessageType.Assistant,
                TokensUsed = fallbackResponse.Length / 4,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _chatMessages.Add(fallbackMessage);
            return fallbackResponse;
        }
    }

    public Task DeleteChatRoomAsync(Guid chatRoomId)
    {
        _logger.LogInformation("Deleting chat room {ChatRoomId}", chatRoomId);

        var chatRoom = _chatRooms.FirstOrDefault(cr => cr.Id == chatRoomId);
        if (chatRoom != null)
        {
            chatRoom.IsActive = false;
            chatRoom.UpdatedAt = DateTime.UtcNow;
        }

        return Task.CompletedTask;
    }

    public async Task<string> GenerateChatTitleAsync(Guid chatRoomId, string firstMessage)
    {
        _logger.LogInformation("Generating chat title for chat room {ChatRoomId}", chatRoomId);

        try
        {
            // Use LLM to generate a concise title
            var prompt = $"次のメッセージから、簡潔なチャットタイトルを生成してください（30文字以内）。タイトルのみを返してください：\n\n{firstMessage}";
            var title = await _llmOrchestrator.GenerateResponseAsync(prompt, LLMProvider.OpenAI);
            
            // Clean up the title
            title = title.Trim().Trim('"', '「', '」', '『', '』');
            
            if (title.Length > 30)
            {
                title = title.Substring(0, 27) + "...";
            }

            var chatRoom = _chatRooms.FirstOrDefault(cr => cr.Id == chatRoomId);
            if (chatRoom != null)
            {
                chatRoom.Name = title;
                chatRoom.UpdatedAt = DateTime.UtcNow;
            }

            return title;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating chat title for chat room {ChatRoomId}", chatRoomId);
            
            // Fallback to simple title generation
            var words = firstMessage.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var title = words.Length > 0 ? string.Join(" ", words.Take(5)) : "新しいチャット";
            
            if (title.Length > 30)
            {
                title = title.Substring(0, 27) + "...";
            }

            var chatRoom = _chatRooms.FirstOrDefault(cr => cr.Id == chatRoomId);
            if (chatRoom != null)
            {
                chatRoom.Name = title;
                chatRoom.UpdatedAt = DateTime.UtcNow;
            }

            return title;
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

        // Create and save the complete AI message
        var aiMessage = new ChatMessage
        {
            Id = messageId,
            ChatRoomId = chatRoomId,
            UserId = Guid.Empty, // System user for AI responses
            Content = fullResponse,
            Type = MessageType.Assistant,
            TokensUsed = await _llmOrchestrator.EstimateTokenUsageAsync(fullResponse),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _chatMessages.Add(aiMessage);
        
        // Update chat room timestamp
        var chatRoom = _chatRooms.FirstOrDefault(cr => cr.Id == chatRoomId);
        if (chatRoom != null)
        {
            chatRoom.UpdatedAt = DateTime.UtcNow;
        }
        
        _logger.LogInformation("AI message saved with ID {MessageId}", messageId);
    }

    public Task<IEnumerable<ChatMessage>> SearchMessagesAsync(string searchTerm, Guid? chatRoomId = null)
    {
        _logger.LogInformation("Searching messages with term: {SearchTerm}", searchTerm);
        
        var query = _chatMessages.AsQueryable();

        if (chatRoomId.HasValue)
        {
            query = query.Where(cm => cm.ChatRoomId == chatRoomId.Value);
        }

        var results = query
            .Where(cm => cm.Content.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(cm => cm.CreatedAt)
            .AsEnumerable();

        return Task.FromResult(results);
    }
}