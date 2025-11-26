using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using MedicalChatBot.Application.Common.Interfaces;
using MedicalChatBot.Domain.Entities;
using MedicalChatBot.UI.Common;
using Microsoft.Extensions.Logging;

namespace MedicalChatBot.UI.ViewModels;

public class LoginViewModel : INotifyPropertyChanged
{
    private readonly IAuthenticationService _authenticationService;
    private readonly ILogger<LoginViewModel> _logger;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isLoading = false;
    private User? _currentUser;

    public LoginViewModel(IAuthenticationService authenticationService, ILogger<LoginViewModel> logger)
    {
        _authenticationService = authenticationService;
        _logger = logger;
        
        Users = new ObservableCollection<User>();
        
        LoginCommand = new RelayCommand(async () => await LoginAsync(), () => CanLogin());
        ShowRegisterCommand = new RelayCommand(() => ShowRegister?.Invoke());
        LoadUsersCommand = new RelayCommand(() => { /* No-op for now */ });
    }

    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            OnPropertyChanged();
            ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            _password = value;
            OnPropertyChanged();
            ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            _errorMessage = value;
            OnPropertyChanged();
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            _isLoading = value;
            OnPropertyChanged();
            ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
        }
    }

    public User? CurrentUser
    {
        get => _currentUser;
        set
        {
            _currentUser = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<User> Users { get; }
    
    public ICommand LoginCommand { get; }
    public ICommand ShowRegisterCommand { get; }
    public ICommand LoadUsersCommand { get; }

    public event Action<User>? LoginSuccessful;
    public event Action? ShowRegister;

    private bool CanLogin()
    {
        return !IsLoading && !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password);
    }

    private async Task LoginAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var result = await _authenticationService.LoginAsync(Email, Password);
            
            if (result.Success && result.User != null)
            {
                CurrentUser = result.User;
                _logger.LogInformation("Login successful for user: {Email}", Email);
                LoginSuccessful?.Invoke(result.User);
            }
            else
            {
                ErrorMessage = result.ErrorMessage ?? "Login failed";
                _logger.LogWarning("Login failed for user: {Email}", Email);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "An unexpected error occurred";
            _logger.LogError(ex, "Exception during login for user: {Email}", Email);
        }
        finally
        {
            IsLoading = false;
        }
    }



    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}