using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel.Connectors.Google;
using MedicalChatBot.Application.Common.Interfaces;
using MedicalChatBot.Domain.Enums;
using MedicalChatBot.Infrastructure.Configuration;

namespace MedicalChatBot.Infrastructure.Services;

public class LLMOrchestratorService : ILLMOrchestratorService
{
    private readonly LLMSettings _llmSettings;
    private readonly ILogger<LLMOrchestratorService> _logger;
    private readonly Dictionary<LLMProvider, Kernel> _kernels;

    public LLMOrchestratorService(IOptions<LLMSettings> llmSettings, ILogger<LLMOrchestratorService> logger)
    {
        _llmSettings = llmSettings.Value;
        _logger = logger;
        _kernels = new Dictionary<LLMProvider, Kernel>();
        
        InitializeKernels();
    }

    private void InitializeKernels()
    {
        try
        {
            _logger.LogInformation("Initializing LLM kernels...");
            
            // Get API keys from environment variables or configuration
            var openAIApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? _llmSettings.OpenAI.ApiKey;
            var azureApiKey = Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY") ?? _llmSettings.AzureOpenAI.ApiKey;
            var azureEndpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT") ?? _llmSettings.AzureOpenAI.Endpoint;
            var azureDeployment = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME") ?? _llmSettings.AzureOpenAI.DeploymentName;
            var geminiApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? _llmSettings.Gemini.ApiKey;

            _logger.LogInformation("OpenAI API Key available: {Available}", !string.IsNullOrEmpty(openAIApiKey) && openAIApiKey != "your-openai-api-key-here");
            _logger.LogInformation("Azure OpenAI API Key available: {Available}", !string.IsNullOrEmpty(azureApiKey) && azureApiKey != "your-azure-openai-api-key-here");
            _logger.LogInformation("Gemini API Key available: {Available}", !string.IsNullOrEmpty(geminiApiKey) && geminiApiKey != "your-gemini-api-key-here");

            // Initialize OpenAI kernel if API key is provided
            if (!string.IsNullOrEmpty(openAIApiKey) && openAIApiKey != "your-openai-api-key-here")
            {
                var openAIKernel = Kernel.CreateBuilder()
                    .AddOpenAIChatCompletion(
                        modelId: _llmSettings.OpenAI.Model,
                        apiKey: openAIApiKey)
                    .Build();
                
                _kernels[LLMProvider.OpenAI] = openAIKernel;
                _logger.LogInformation("OpenAI kernel initialized successfully");
            }

            // Initialize Azure OpenAI kernel if settings are provided
            if (!string.IsNullOrEmpty(azureApiKey) && 
                !string.IsNullOrEmpty(azureEndpoint) &&
                azureApiKey != "your-azure-openai-api-key-here")
            {
                var azureKernel = Kernel.CreateBuilder()
                    .AddAzureOpenAIChatCompletion(
                        deploymentName: azureDeployment,
                        endpoint: azureEndpoint,
                        apiKey: azureApiKey)
                    .Build();
                
                _kernels[LLMProvider.AzureOpenAI] = azureKernel;
                _logger.LogInformation("Azure OpenAI kernel initialized successfully");
            }

            // Initialize Gemini kernel if API key is provided
            if (!string.IsNullOrEmpty(geminiApiKey) && geminiApiKey != "your-gemini-api-key-here")
            {
                var geminiKernel = Kernel.CreateBuilder()
                    .AddGoogleAIGeminiChatCompletion(
                        modelId: _llmSettings.Gemini.Model,
                        apiKey: geminiApiKey)
                    .Build();
                
                _kernels[LLMProvider.Gemini] = geminiKernel;
                _logger.LogInformation("Gemini kernel initialized successfully");
            }
            
            _logger.LogInformation("LLM kernel initialization completed. Available providers: {Providers}", 
                string.Join(", ", _kernels.Keys));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing LLM kernels");
        }
    }

    public async Task<string> GenerateResponseAsync(string prompt, LLMProvider? provider = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var selectedProvider = provider ?? GetDefaultProvider();
            
            _logger.LogInformation("Attempting to use provider: {Provider}. Available providers: {AvailableProviders}", 
                selectedProvider, string.Join(", ", _kernels.Keys));
            
            if (!IsProviderAvailable(selectedProvider))
            {
                _logger.LogWarning("Provider {Provider} not available, falling back to mock response", selectedProvider);
                return GenerateMockResponse(prompt);
            }

            var kernel = _kernels[selectedProvider];
            var settings = GetExecutionSettings(selectedProvider);
            
            var medicalPrompt = $@"You are a medical AI assistant. Please provide helpful, accurate medical information while being clear that you cannot replace professional medical advice.

User question: {prompt}

Please respond in a professional, empathetic manner and always recommend consulting with healthcare professionals for serious concerns.";

            var response = await kernel.InvokePromptAsync(medicalPrompt, new KernelArguments(settings));
            
            _logger.LogInformation("Generated response using {Provider} provider", selectedProvider);
            return response.GetValue<string>() ?? "I apologize, but I couldn't generate a response at this time.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating response with provider {Provider}", provider);
            return GenerateMockResponse(prompt);
        }
    }

    public async Task<string> GenerateStreamingResponseAsync(string prompt, LLMProvider? provider = null, CancellationToken cancellationToken = default)
    {
        // For now, return the same as non-streaming
        // In a real implementation, this would use streaming APIs
        return await GenerateResponseAsync(prompt, provider, cancellationToken);
    }

    public async IAsyncEnumerable<string> GenerateResponseStreamAsync(string prompt, LLMProvider? provider = null, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var selectedProvider = provider ?? GetDefaultProvider();
        
        _logger.LogInformation("Streaming response using provider: {Provider}", selectedProvider);
        
        if (!IsProviderAvailable(selectedProvider))
        {
            _logger.LogWarning("Provider {Provider} not available, using mock streaming", selectedProvider);
            await foreach (var chunk in GenerateMockStreamingResponse(prompt, cancellationToken))
            {
                yield return chunk;
            }
            yield break;
        }

        var kernel = _kernels[selectedProvider];
        var settings = GetExecutionSettings(selectedProvider);
        
        // Detect language and use appropriate system prompt
        var medicalPrompt = GetLocalizedSystemPrompt(prompt);

        var chunkCount = 0;
        await foreach (var chunk in kernel.InvokePromptStreamingAsync<string>(medicalPrompt, new KernelArguments(settings), cancellationToken: cancellationToken))
        {
            if (!string.IsNullOrEmpty(chunk))
            {
                chunkCount++;
                _logger.LogDebug("LLM chunk {ChunkCount}: {Chunk}", chunkCount, chunk);
                yield return chunk;
            }
        }
        _logger.LogInformation("LLM streaming completed. Total chunks: {ChunkCount}", chunkCount);
    }

    private string GetLocalizedSystemPrompt(string userMessage)
    {
        // Detect if message contains Japanese characters
        var containsJapanese = userMessage.Any(c => 
            (c >= 0x3040 && c <= 0x309F) || // Hiragana
            (c >= 0x30A0 && c <= 0x30FF) || // Katakana
            (c >= 0x4E00 && c <= 0x9FAF));  // Kanji

        if (containsJapanese)
        {
            return $@"あなたは医療AIアシスタントです。正確で役立つ医療情報を提供してください。ただし、専門的な医療アドバイスの代わりにはならないことを明確にしてください。

ユーザーの質問: {userMessage}

プロフェッショナルで共感的な態度で回答し、深刻な懸念事項については必ず医療専門家に相談することを推奨してください。日本語で回答してください。";
        }
        else
        {
            return $@"You are a medical AI assistant. Please provide helpful, accurate medical information while being clear that you cannot replace professional medical advice.

User question: {userMessage}

Please respond in a professional, empathetic manner and always recommend consulting with healthcare professionals for serious concerns.";
        }
    }

    private async IAsyncEnumerable<string> GenerateMockStreamingResponse(string prompt, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var response = GenerateMockResponse(prompt);
        var words = response.Split(' ');
        
        foreach (var word in words)
        {
            if (cancellationToken.IsCancellationRequested)
                yield break;
                
            yield return word + " ";
            await Task.Delay(50, cancellationToken); // Simulate streaming delay
        }
    }

    public Task<int> EstimateTokenUsageAsync(string text)
    {
        // Simple token estimation: roughly 4 characters per token
        var estimatedTokens = (int)Math.Ceiling(text.Length / 4.0);
        return Task.FromResult(estimatedTokens);
    }

    public bool IsProviderAvailable(LLMProvider provider)
    {
        return _kernels.ContainsKey(provider);
    }

    private LLMProvider GetDefaultProvider()
    {
        if (Enum.TryParse<LLMProvider>(_llmSettings.DefaultProvider, out var provider) && IsProviderAvailable(provider))
        {
            return provider;
        }
        
        // Return first available provider or Mock as fallback
        var firstAvailable = _kernels.Keys.FirstOrDefault();
        if (firstAvailable != default(LLMProvider))
        {
            return firstAvailable;
        }
        
        // If no providers are available, return Mock
        return LLMProvider.Mock;
    }

    private PromptExecutionSettings GetExecutionSettings(LLMProvider provider)
    {
        return provider switch
        {
            LLMProvider.OpenAI => new OpenAIPromptExecutionSettings
            {
                MaxTokens = _llmSettings.OpenAI.MaxTokens,
                Temperature = _llmSettings.OpenAI.Temperature
            },
            LLMProvider.AzureOpenAI => new OpenAIPromptExecutionSettings
            {
                MaxTokens = _llmSettings.AzureOpenAI.MaxTokens,
                Temperature = _llmSettings.AzureOpenAI.Temperature
            },
            LLMProvider.Gemini => new GeminiPromptExecutionSettings
            {
                MaxTokens = _llmSettings.Gemini.MaxTokens,
                Temperature = _llmSettings.Gemini.Temperature
            },
            _ => new PromptExecutionSettings()
        };
    }

    private string GenerateMockResponse(string prompt)
    {
        var mockResponses = new[]
        {
            $"Thank you for your question about '{prompt}'. As a medical AI assistant, I understand your concern. While I can provide general medical information, I always recommend consulting with a qualified healthcare professional for personalized medical advice.",
            $"I appreciate you asking about '{prompt}'. This is an important health topic. Based on general medical knowledge, I can share some information, but please remember that this doesn't replace professional medical consultation.",
            $"Your question regarding '{prompt}' is very relevant. In general medical practice, there are several considerations for this topic. However, I strongly encourage you to discuss this with your healthcare provider for advice specific to your situation."
        };

        var random = new Random();
        return mockResponses[random.Next(mockResponses.Length)];
    }
}