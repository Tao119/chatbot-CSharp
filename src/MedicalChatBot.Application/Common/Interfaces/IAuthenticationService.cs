using MedicalChatBot.Domain.Entities;

namespace MedicalChatBot.Application.Common.Interfaces;

public interface IAuthenticationService
{
    Task<AuthenticationResult> LoginAsync(string email, string password);
    Task<AuthenticationResult> RegisterAsync(string email, string password, string firstName, string lastName, string department, Guid hospitalId);
    Task<bool> ValidateTokenAsync(string token);
    Task<User?> GetUserFromTokenAsync(string token);
    string GenerateToken(User user);
}

public class AuthenticationResult
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public User? User { get; set; }
    public string? ErrorMessage { get; set; }
}