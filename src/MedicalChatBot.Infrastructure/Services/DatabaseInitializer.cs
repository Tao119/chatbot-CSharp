using System.Linq;
using MedicalChatBot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MedicalChatBot.Infrastructure.Services;

public class DatabaseInitializer : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(IServiceProvider serviceProvider, ILogger<DatabaseInitializer> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        try
        {
            _logger.LogInformation("Initializing database...");
            
            // Test connection first
            if (await context.Database.CanConnectAsync(cancellationToken))
            {
                _logger.LogInformation("Database connection successful.");
                
                // Always apply migrations to ensure database is up to date
                _logger.LogInformation("Applying migrations...");
                await context.Database.MigrateAsync(cancellationToken);
                _logger.LogInformation("Migrations applied successfully.");
                
                // Seed data (skip for now - using manual data)
                // await SeedData.SeedAsync(context);
                
                _logger.LogInformation("Database initialization completed successfully.");
            }
            else
            {
                _logger.LogWarning("Cannot connect to database. Skipping initialization.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initializing the database.");
            // Don't throw - allow app to continue without database
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}