using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Extensions.DependencyInjection;
using MedicalChatBot.UI.ViewModels;

namespace MedicalChatBot.UI.Views;

public partial class MainWindow : Window
{
    private readonly IServiceProvider _serviceProvider;

    public MainWindow()
    {
        InitializeComponent();
        _serviceProvider = App.ServiceProvider!;
    }

    private void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        var loginViewModel = _serviceProvider.GetRequiredService<LoginViewModel>();
        var loginWindow = new LoginWindow(loginViewModel);
        loginWindow.ShowDialog(this);
    }

    private void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        var registerViewModel = _serviceProvider.GetRequiredService<RegisterViewModel>();
        var registerWindow = new RegisterWindow(registerViewModel);
        registerWindow.ShowDialog(this);
    }
}