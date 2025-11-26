using MedicalChatBot.Application.Common.Interfaces;
using MedicalChatBot.Domain.Entities;
using MedicalChatBot.Domain.Enums;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;

namespace MedicalChatBot.Infrastructure.Services;

public class SimpleAuthenticationService : IAuthenticationService
{
    private readonly ILogger<SimpleAuthenticationService> _logger;
    private readonly IConfiguration _configuration;
    private readonly string _jwtSecret;
    private readonly string _jwtIssuer;
    private readonly int _jwtExpirationMinutes;

    // Hardcoded test users for MVP
    private readonly List<User> _testUsers = new()
    {
        new User
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Email = "admin@samplemedical.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            FirstName = "System",
            LastName = "Administrator",
            Department = "Administration",
            Role = UserRole.SuperAdmin,
            HospitalId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        },
        new User
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Email = "staff@samplemedical.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Staff123!"),
            FirstName = "Medical",
            LastName = "Staff",
            Department = "General Medicine",
            Role = UserRole.Staff,
            HospitalId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        }
    };

    public SimpleAuthenticationService(ILogger<SimpleAuthenticationService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
        _jwtSecret = _configuration["Jwt:Secret"] ?? "your-super-secret-key-that-is-at-least-32-characters-long";
        _jwtIssuer = _configuration["Jwt:Issuer"] ?? "MedicalChatBot";
        _jwtExpirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "480");
    }

    public async Task<AuthenticationResult> LoginAsync(string email, string password)
    {
        try
        {
            _logger.LogInformation("Login attempt for email: {Email}", email);
            
            var user = _testUsers.FirstOrDefault(u => u.Email == email && u.IsActive);
            if (user == null)
            {
                _logger.LogWarning("User not found: {Email}", email);
                return new AuthenticationResult
                {
                    Success = false,
                    ErrorMessage = "Invalid email or password"
                };
            }

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                _logger.LogWarning("Invalid password for user: {Email}", email);
                return new AuthenticationResult
                {
                    Success = false,
                    ErrorMessage = "Invalid email or password"
                };
            }

            var token = GenerateToken(user);
            _logger.LogInformation("Login successful for user: {Email}", email);

            return new AuthenticationResult
            {
                Success = true,
                Token = token,
                User = user
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for email: {Email}", email);
            return new AuthenticationResult
            {
                Success = false,
                ErrorMessage = "An error occurred during login"
            };
        }
    }

    public async Task<AuthenticationResult> RegisterAsync(string email, string password, string firstName, string lastName, string department, Guid hospitalId)
    {
        try
        {
            if (_testUsers.Any(u => u.Email == email))
            {
                return new AuthenticationResult
                {
                    Success = false,
                    ErrorMessage = "Email already exists"
                };
            }

            var newUser = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                FirstName = firstName,
                LastName = lastName,
                Department = department,
                Role = UserRole.Staff,
                HospitalId = hospitalId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _testUsers.Add(newUser);
            var token = GenerateToken(newUser);

            _logger.LogInformation("New user registered: {Email}", email);

            return new AuthenticationResult
            {
                Success = true,
                Token = token,
                User = newUser
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration for email: {Email}", email);
            return new AuthenticationResult
            {
                Success = false,
                ErrorMessage = "An error occurred during registration"
            };
        }
    }

    public string GenerateToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtSecret);
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("HospitalId", user.HospitalId.ToString()),
                new Claim("Department", user.Department)
            }),
            Expires = DateTime.UtcNow.AddMinutes(_jwtExpirationMinutes),
            Issuer = _jwtIssuer,
            Audience = _jwtIssuer,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public Task<bool> ValidateTokenAsync(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSecret);

            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _jwtIssuer,
                ValidateAudience = true,
                ValidAudience = _jwtIssuer,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    public Task<User?> GetUserFromTokenAsync(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSecret);

            var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _jwtIssuer,
                ValidateAudience = true,
                ValidAudience = _jwtIssuer,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out Guid userId))
            {
                var user = _testUsers.FirstOrDefault(u => u.Id == userId);
                return Task.FromResult(user);
            }

            return Task.FromResult<User?>(null);
        }
        catch
        {
            return Task.FromResult<User?>(null);
        }
    }
}