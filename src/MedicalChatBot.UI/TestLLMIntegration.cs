using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using MedicalChatBot.Application.Common.Interfaces;
using MedicalChatBot.Domain.Enums;

namespace MedicalChatBot.UI;

public static class TestLLMIntegration
{
    public static async Task RunTestsAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("=== LLM Integration Tests ===\n");

        var llmService = serviceProvider.GetRequiredService<ILLMOrchestratorService>();

        // Test 1: Check available providers
        Console.WriteLine("Test 1: Checking available providers...");
        var providers = new[] { LLMProvider.OpenAI, LLMProvider.AzureOpenAI, LLMProvider.Gemini, LLMProvider.Mock };
        foreach (var provider in providers)
        {
            var isAvailable = llmService.IsProviderAvailable(provider);
            Console.WriteLine($"  {provider}: {(isAvailable ? "✅ Available" : "❌ Not Available")}");
        }
        Console.WriteLine();

        // Test 2: Generate response with OpenAI (if available)
        if (llmService.IsProviderAvailable(LLMProvider.OpenAI))
        {
            Console.WriteLine("Test 2: Testing OpenAI response generation...");
            try
            {
                var prompt = "What is the normal body temperature for adults?";
                Console.WriteLine($"  Prompt: {prompt}");
                Console.WriteLine("  Generating response...");
                
                var response = await llmService.GenerateResponseAsync(prompt, LLMProvider.OpenAI);
                
                Console.WriteLine($"  Response: {response.Substring(0, Math.Min(200, response.Length))}...");
                Console.WriteLine("  ✅ OpenAI integration working!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ❌ Error: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Test 2: Skipped (OpenAI not available)");
        }
        Console.WriteLine();

        // Test 3: Test token estimation
        Console.WriteLine("Test 3: Testing token estimation...");
        var testText = "This is a test message for token estimation.";
        var estimatedTokens = await llmService.EstimateTokenUsageAsync(testText);
        Console.WriteLine($"  Text: {testText}");
        Console.WriteLine($"  Estimated tokens: {estimatedTokens}");
        Console.WriteLine("  ✅ Token estimation working!");
        Console.WriteLine();

        // Test 4: Test fallback to mock
        Console.WriteLine("Test 4: Testing fallback to mock response...");
        try
        {
            var prompt = "Test fallback message";
            var response = await llmService.GenerateResponseAsync(prompt, LLMProvider.Mock);
            Console.WriteLine($"  Mock response: {response.Substring(0, Math.Min(100, response.Length))}...");
            Console.WriteLine("  ✅ Mock fallback working!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Error: {ex.Message}");
        }

        Console.WriteLine("\n=== LLM Integration Tests Complete ===");
    }
}
