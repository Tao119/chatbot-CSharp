using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MedicalChatBot.UI.Views;
using MedicalChatBot.UI.ViewModels;
using MedicalChatBot.Application.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using MedicalChatBot.Application;
using MedicalChatBot.Infrastructure;

namespace MedicalChatBot.UI;

public partial class App : Avalonia.Application
{
    private IHost? _host;
    public static IServiceProvider? ServiceProvider { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override async void OnFrameworkInitializationCompleted()
    {
        try
        {
            // Load environment variables from .env file FIRST
            DotNetEnv.Env.Load();
            
            // Debug: Check if connection string is loaded
            var connStr = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
            System.Diagnostics.Debug.WriteLine($"Connection string from env: {connStr}");
            
            var builder = Host.CreateDefaultBuilder();
            
            builder.ConfigureAppConfiguration((context, config) =>
            {
                // Clear default configuration sources
                config.Sources.Clear();
                
                // Add appsettings.json from the application directory
                var appDir = AppDomain.CurrentDomain.BaseDirectory;
                config.SetBasePath(appDir);
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                
                // Then override with environment variables
                config.AddEnvironmentVariables();
            });
            
            builder.ConfigureServices((context, services) =>
            {
                services.AddApplication();
                services.AddInfrastructure(context.Configuration);
                
                // Register UI services
                services.AddTransient<MainWindow>();
                services.AddTransient<LoginWindow>();
                services.AddTransient<RegisterWindow>();
                services.AddTransient<LoginViewModel>();
                services.AddTransient<RegisterViewModel>();
                services.AddTransient<ChatViewModel>();
            });

            _host = builder.Build();
            ServiceProvider = _host.Services;

            // Start the host to initialize services (this will run DatabaseInitializer)
            await _host.StartAsync();

            // Initialize LLM Orchestrator Service to check providers
            try
            {
                var llmService = ServiceProvider.GetRequiredService<ILLMOrchestratorService>();
                // This will trigger the constructor and initialization
                System.Diagnostics.Debug.WriteLine("LLM Orchestrator Service initialized");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LLM Orchestrator Service initialization failed: {ex.Message}");
            }

            // Run LLM Integration Tests (disabled - verified working with OpenAI API)
            // Uncomment to test LLM integration
            // try
            // {
            //     await TestLLMIntegration.RunTestsAsync(ServiceProvider);
            // }
            // catch (Exception ex)
            // {
            //     System.Diagnostics.Debug.WriteLine($"LLM Integration tests failed: {ex.Message}");
            // }

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                try
                {
                    // Create LoginViewModel manually
                    var authService = ServiceProvider.GetRequiredService<IAuthenticationService>();
                    var logger = ServiceProvider.GetRequiredService<ILogger<LoginViewModel>>();
                    var loginViewModel = new LoginViewModel(authService, logger);
                    
                    var loginWindow = new LoginWindow(loginViewModel)
                    {
                        Title = "CHATBOT AI - Login",
                        Width = 450,
                        Height = 700
                    };
                    
                    desktop.MainWindow = loginWindow;
                    loginWindow.Show();
                }
                catch (Exception ex)
                {
                    // Fallback to simple LoginWindow
                    var loginWindow = new LoginWindow()
                    {
                        Title = "CHATBOT AI - Login (Fallback)",
                        Width = 450,
                        Height = 700
                    };
                    desktop.MainWindow = loginWindow;
                    loginWindow.Show();
                }
            }

            base.OnFrameworkInitializationCompleted();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Application initialization failed: {ex.Message}");
            
            // Fallback initialization
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow();
            }
            
            base.OnFrameworkInitializationCompleted();
        }
    }


}