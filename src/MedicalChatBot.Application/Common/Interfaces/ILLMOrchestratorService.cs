using MedicalChatBot.Domain.Enums;

namespace MedicalChatBot.Application.Common.Interfaces;

public interface ILLMOrchestratorService
{
    Task<string> GenerateResponseAsync(string prompt, LLMProvider? provider = null, CancellationToken cancellationToken = default);
    Task<string> GenerateStreamingResponseAsync(string prompt, LLMProvider? provider = null, CancellationToken cancellationToken = default);
    IAsyncEnumerable<string> GenerateResponseStreamAsync(string prompt, LLMProvider? provider = null, CancellationToken cancellationToken = default);
    Task<int> EstimateTokenUsageAsync(string text);
    bool IsProviderAvailable(LLMProvider provider);
}