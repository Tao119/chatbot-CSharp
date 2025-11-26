using Avalonia.Controls;
using MedicalChatBot.UI.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MedicalChatBot.UI.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    public LoginWindow(LoginViewModel viewModel) : this()
    {
        DataContext = viewModel;
        
        viewModel.LoginSuccessful += OnLoginSuccessful;
        viewModel.ShowRegister += OnShowRegister;
    }

    private void OnLoginSuccessful(Domain.Entities.User user)
    {
        // Open chat window and close login window
        var chatViewModel = App.ServiceProvider?.GetService<ChatViewModel>();
        if (chatViewModel != null)
        {
            var chatWindow = new ChatWindow(chatViewModel);
            _ = chatViewModel.InitializeAsync(user.Id);
            chatWindow.Show();
            Close();
        }
    }

    private void OnShowRegister()
    {
        var registerWindow = App.ServiceProvider?.GetService<RegisterWindow>();
        if (registerWindow != null)
        {
            registerWindow.Show();
            Close();
        }
    }
}