using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using MedicalChatBot.Infrastructure.Data;
using MedicalChatBot.Infrastructure.Services;
using MedicalChatBot.Infrastructure.Repositories;
using MedicalChatBot.Infrastructure.Configuration;
using MedicalChatBot.Application.Common.Interfaces;
using Serilog;

namespace MedicalChatBot.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database - Configure Npgsql to use unquoted identifiers (lowercase)
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
            // Use snake_case naming convention for PostgreSQL
            options.UseSnakeCaseNamingConvention();
        });

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IChatRoomRepository, ChatRoomRepository>();
        services.AddScoped<IChatMessageRepository, ChatMessageRepository>();

        // Configuration
        services.Configure<LLMSettings>(options => configuration.GetSection("LLM").Bind(options));

        // Services
        services.AddScoped<IAuthenticationService, SimpleAuthenticationService>();
        services.AddSingleton<ILLMOrchestratorService, LLMOrchestratorService>();
        
        // Use SimpleChatService (in-memory) for now - database integration has issues
        services.AddSingleton<IChatService, SimpleChatService>();

        // Logging
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        services.AddLogging(loggingBuilder => loggingBuilder.AddSerilog());

        // Database initialization
        services.AddHostedService<Services.DatabaseInitializer>();

        return services;
    }
}