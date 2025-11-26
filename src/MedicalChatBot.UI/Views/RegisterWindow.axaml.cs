using Avalonia.Controls;
using MedicalChatBot.UI.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MedicalChatBot.UI.Views;

public partial class RegisterWindow : Window
{
    public RegisterWindow()
    {
        InitializeComponent();
    }

    public RegisterWindow(RegisterViewModel viewModel) : this()
    {
        DataContext = viewModel;
        
        viewModel.RegistrationSuccessful += OnRegistrationSuccessful;
        viewModel.ShowLogin += OnShowLogin;
    }

    private void OnRegistrationSuccessful()
    {
        // Open main window and close register window
        var mainWindow = App.ServiceProvider?.GetService<MainWindow>();
        if (mainWindow != null)
        {
            mainWindow.Show();
            Close();
        }
    }

    private void OnShowLogin()
    {
        var loginWindow = App.ServiceProvider?.GetService<LoginWindow>();
        if (loginWindow != null)
        {
            loginWindow.Show();
            Close();
        }
    }
}