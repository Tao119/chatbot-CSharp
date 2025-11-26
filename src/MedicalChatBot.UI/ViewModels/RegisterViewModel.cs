using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using MedicalChatBot.Application.Common.Interfaces;
using MedicalChatBot.UI.Common;
using Microsoft.Extensions.Logging;

namespace MedicalChatBot.UI.ViewModels;

public class RegisterViewModel : INotifyPropertyChanged
{
    private readonly IAuthenticationService _authenticationService;
    private readonly ILogger<RegisterViewModel> _logger;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _department = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isLoading = false;

    public RegisterViewModel(IAuthenticationService authenticationService, ILogger<RegisterViewModel> logger)
    {
        _authenticationService = authenticationService;
        _logger = logger;
        RegisterCommand = new RelayCommand(async () => await RegisterAsync(), () => CanRegister());
        ShowLoginCommand = new RelayCommand(() => ShowLogin?.Invoke());
    }

    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            OnPropertyChanged();
            ((RelayCommand)RegisterCommand).RaiseCanExecuteChanged();
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            _password = value;
            OnPropertyChanged();
            ((RelayCommand)RegisterCommand).RaiseCanExecuteChanged();
        }
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            _confirmPassword = value;
            OnPropertyChanged();
            ((RelayCommand)RegisterCommand).RaiseCanExecuteChanged();
        }
    }

    public string FirstName
    {
        get => _firstName;
        set
        {
            _firstName = value;
            OnPropertyChanged();
            ((RelayCommand)RegisterCommand).RaiseCanExecuteChanged();
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            _lastName = value;
            OnPropertyChanged();
            ((RelayCommand)RegisterCommand).RaiseCanExecuteChanged();
        }
    }

    public string Department
    {
        get => _department;
        set
        {
            _department = value;
            OnPropertyChanged();
            ((RelayCommand)RegisterCommand).RaiseCanExecuteChanged();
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
            ((RelayCommand)RegisterCommand).RaiseCanExecuteChanged();
        }
    }

    public ICommand RegisterCommand { get; }
    public ICommand ShowLoginCommand { get; }

    public event Action? RegistrationSuccessful;
    public event Action? ShowLogin;

    private bool CanRegister()
    {
        return !IsLoading && 
               !string.IsNullOrWhiteSpace(Email) && 
               !string.IsNullOrWhiteSpace(Password) && 
               !string.IsNullOrWhiteSpace(ConfirmPassword) &&
               !string.IsNullOrWhiteSpace(FirstName) &&
               !string.IsNullOrWhiteSpace(LastName) &&
               !string.IsNullOrWhiteSpace(Department) &&
               Password == ConfirmPassword;
    }

    private async Task RegisterAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Passwords do not match";
                return;
            }

            // Default hospital ID for MVP
            var hospitalId = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var result = await _authenticationService.RegisterAsync(Email, Password, FirstName, LastName, Department, hospitalId);
            
            if (result.Success)
            {
                _logger.LogInformation("Registration successful for user: {Email}", Email);
                RegistrationSuccessful?.Invoke();
            }
            else
            {
                ErrorMessage = result.ErrorMessage ?? "Registration failed";
                _logger.LogWarning("Registration failed for user: {Email}", Email);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "An unexpected error occurred";
            _logger.LogError(ex, "Exception during registration for user: {Email}", Email);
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