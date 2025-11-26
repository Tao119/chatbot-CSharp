using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Extensions.Logging;
using MedicalChatBot.Application.Common.Interfaces;
using MedicalChatBot.Domain.Entities;
using MedicalChatBot.Domain.Enums;
using MedicalChatBot.UI.Common;

namespace MedicalChatBot.UI.ViewModels;

public class ChatViewModel : INotifyPropertyChanged
{
    private readonly IChatService _chatService;
    private readonly ILogger<ChatViewModel> _logger;
    private ChatRoom? _currentChatRoom;
    private string _messageText = string.Empty;
    private bool _isLoading = false;
    private bool _isSending = false;
    private bool _isAIResponding = false;
    private Guid _currentUserId;
    private bool _isNewChat = true;

    private string _searchText = string.Empty;
    private ObservableCollection<ChatRoomViewModel> _allChatRooms = new ObservableCollection<ChatRoomViewModel>();

    public ChatViewModel(IChatService chatService, ILogger<ChatViewModel> logger)
    {
        _chatService = chatService;
        _logger = logger;
        
        Messages = new ObservableCollection<ChatMessageViewModel>();
        ChatRooms = new ObservableCollection<ChatRoomViewModel>();
        
        SendMessageCommand = new RelayCommand(async () => await SendMessageAsync(), () => CanSendMessage());
        StartNewChatCommand = new RelayCommand(() => StartNewChat());
        LoadChatRoomCommand = new RelayCommand<ChatRoomViewModel>(async (room) => await LoadChatRoomAsync(room));
        DeleteChatRoomCommand = new RelayCommand<ChatRoomViewModel>(async (room) => await DeleteChatRoomWithConfirmationAsync(room));
        RenameChatRoomCommand = new RelayCommand<ChatRoomViewModel>(async (room) => await RenameChatRoomAsync(room));
    }

    public ObservableCollection<ChatMessageViewModel> Messages { get; }
    public ObservableCollection<ChatRoomViewModel> ChatRooms { get; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged();
            FilterChatRooms();
        }
    }

    public ChatRoom? CurrentChatRoom
    {
        get => _currentChatRoom;
        set
        {
            _currentChatRoom = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CurrentChatRoomName));
            OnPropertyChanged(nameof(CurrentPatientId));
            ((RelayCommand)SendMessageCommand).RaiseCanExecuteChanged();
        }
    }

    public string CurrentChatRoomName
    {
        get
        {
            if (CurrentChatRoom != null)
            {
                return CurrentChatRoom.Name;
            }
            // Return localized "New Chat" text
            return Services.LocalizationService.Instance["Chat.NewChatTitle"];
        }
    }

    public string CurrentPatientId
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(_currentPatientId))
            {
                return _currentPatientId;
            }
            if (CurrentChatRoom != null)
            {
                return CurrentChatRoom.PatientId;
            }
            return string.Empty;
        }
    }

    public string MessageText
    {
        get => _messageText;
        set
        {
            _messageText = value;
            OnPropertyChanged();
            ((RelayCommand)SendMessageCommand).RaiseCanExecuteChanged();
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    public bool IsSending
    {
        get => _isSending;
        set
        {
            _isSending = value;
            OnPropertyChanged();
            ((RelayCommand)SendMessageCommand).RaiseCanExecuteChanged();
        }
    }

    public bool IsAIResponding
    {
        get => _isAIResponding;
        set
        {
            _isAIResponding = value;
            OnPropertyChanged();
        }
    }

    public Guid CurrentUserId
    {
        get => _currentUserId;
        set
        {
            _currentUserId = value;
            OnPropertyChanged();
        }
    }

    public ICommand SendMessageCommand { get; }
    public ICommand StartNewChatCommand { get; }
    public ICommand LoadChatRoomCommand { get; }
    public ICommand DeleteChatRoomCommand { get; }
    public ICommand RenameChatRoomCommand { get; }

    public event EventHandler<ChatRoom>? RenameRoomRequested;
    public event EventHandler? NewChatWithPatientIdRequested;
    public event EventHandler<DuplicatePatientIdEventArgs>? DuplicatePatientIdDetected;

    public class DuplicatePatientIdEventArgs : EventArgs
    {
        public string PatientId { get; set; } = string.Empty;
        public List<ChatRoomViewModel> ExistingRooms { get; set; } = new();
        public TaskCompletionSource<bool> CompletionSource { get; set; } = new();
    }

    public async Task InitializeAsync(Guid userId)
    {
        CurrentUserId = userId;
        await LoadChatRoomsAsync();
        
        // UI will handle showing patient ID dialog if no chat rooms exist
    }

    private async Task LoadChatRoomsAsync()
    {
        try
        {
            IsLoading = true;
            var chatRooms = await _chatService.GetUserChatRoomsAsync(CurrentUserId);
            
            _allChatRooms.Clear();
            foreach (var room in chatRooms)
            {
                _allChatRooms.Add(new ChatRoomViewModel(room));
            }
            
            FilterChatRooms();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading chat rooms for user {UserId}", CurrentUserId);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void FilterChatRooms()
    {
        ChatRooms.Clear();
        
        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? _allChatRooms
            : _allChatRooms.Where(r => 
                r.PatientId.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                r.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
        
        foreach (var room in filtered)
        {
            ChatRooms.Add(room);
        }
    }

    private void StartNewChat()
    {
        // Request patient ID from UI
        NewChatWithPatientIdRequested?.Invoke(this, EventArgs.Empty);
    }

    public async Task<bool> CheckDuplicatePatientIdAsync(string patientId)
    {
        // Check for duplicate patient IDs
        var existingRooms = _allChatRooms
            .Where(r => r.PatientId.Equals(patientId, StringComparison.OrdinalIgnoreCase))
            .ToList();
        
        if (existingRooms.Any())
        {
            // Raise event to show duplicate confirmation dialog
            var args = new DuplicatePatientIdEventArgs
            {
                PatientId = patientId,
                ExistingRooms = existingRooms
            };
            
            DuplicatePatientIdDetected?.Invoke(this, args);
            
            // Wait for user decision
            return await args.CompletionSource.Task;
        }
        
        return true; // No duplicates, proceed
    }

    public void StartNewChatWithPatientId(string patientId)
    {
        // Clear selection from all rooms
        foreach (var room in ChatRooms)
        {
            room.IsSelected = false;
        }
        
        // Clear current chat
        CurrentChatRoom = null;
        Messages.Clear();
        _isNewChat = true;
        _currentPatientId = patientId;
        
        // Update UI
        OnPropertyChanged(nameof(CurrentPatientId));
        ((RelayCommand)SendMessageCommand).RaiseCanExecuteChanged();
        
        _logger.LogInformation("Started new chat session for patient {PatientId}", patientId);
    }

    private string _currentPatientId = string.Empty;

    private async Task LoadChatRoomAsync(ChatRoomViewModel? chatRoomViewModel)
    {
        if (chatRoomViewModel == null) return;

        try
        {
            IsLoading = true;
            
            // Update selection
            foreach (var room in ChatRooms)
            {
                room.IsSelected = room.Id == chatRoomViewModel.Id;
            }
            
            CurrentChatRoom = chatRoomViewModel.ChatRoom;
            _currentPatientId = chatRoomViewModel.PatientId;
            _isNewChat = false;
            
            // Update send button state
            ((RelayCommand)SendMessageCommand).RaiseCanExecuteChanged();
            
            var messages = await _chatService.GetChatHistoryAsync(chatRoomViewModel.Id);
            
            Messages.Clear();
            foreach (var message in messages)
            {
                Messages.Add(new ChatMessageViewModel(message));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading chat room {ChatRoomId}", chatRoomViewModel.Id);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(MessageText)) return;

        try
        {
            IsSending = true;
            var messageContent = MessageText.Trim();
            MessageText = string.Empty;

            // If this is a new chat, create the room first
            if (_isNewChat)
            {
                var tempName = $"Patient {_currentPatientId}";
                var newChatRoom = await _chatService.CreateChatRoomAsync(CurrentUserId, tempName, _currentPatientId);
                CurrentChatRoom = newChatRoom;
                _isNewChat = false;
                
                // Add to list and select it
                var newRoomViewModel = new ChatRoomViewModel(newChatRoom) { IsSelected = true };
                _allChatRooms.Insert(0, newRoomViewModel);
                ChatRooms.Insert(0, newRoomViewModel);
            }

            if (CurrentChatRoom == null) return;

            // Send user message
            var userMessage = await _chatService.SendMessageAsync(CurrentChatRoom.Id, CurrentUserId, messageContent);
            Messages.Add(new ChatMessageViewModel(userMessage));

            IsSending = false;
            IsAIResponding = true;

            // Create placeholder message for AI response
            var aiMessageId = Guid.NewGuid();
            var aiMessageViewModel = new ChatMessageViewModel(new ChatMessage
            {
                Id = aiMessageId,
                ChatRoomId = CurrentChatRoom.Id,
                UserId = Guid.Empty,
                Content = "",
                Type = MessageType.Assistant,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            Messages.Add(aiMessageViewModel);

            // Stream AI response
            var chunkCount = 0;
            await foreach (var chunk in _chatService.ProcessAIResponseStreamAsync(CurrentChatRoom.Id, aiMessageId, messageContent))
            {
                chunkCount++;
                
                // Hide "thinking" indicator after first chunk
                if (chunkCount == 1)
                {
                    IsAIResponding = false;
                }
                
                aiMessageViewModel.Content += chunk;
                
                // Notify UI to trigger auto-scroll every few chunks
                if (chunkCount % 3 == 0 || chunkCount == 1)
                {
                    OnPropertyChanged(nameof(Messages));
                }
                
                _logger.LogDebug("UI received chunk {ChunkCount}, current content length: {Length}", chunkCount, aiMessageViewModel.Content.Length);
            }

            // Final notification to ensure scroll is at bottom
            OnPropertyChanged(nameof(Messages));
            
            _logger.LogInformation("UI streaming completed. Total chunks: {ChunkCount}, Final content length: {Length}", chunkCount, aiMessageViewModel.Content.Length);

            // Generate title if this is the first message
            if (Messages.Count(m => m.Type == MessageType.User) == 1)
            {
                var title = await _chatService.GenerateChatTitleAsync(CurrentChatRoom.Id, messageContent);
                CurrentChatRoom.Name = title;
                
                // Update the room in the list
                var roomViewModel = ChatRooms.FirstOrDefault(r => r.Id == CurrentChatRoom.Id);
                if (roomViewModel != null)
                {
                    var index = ChatRooms.IndexOf(roomViewModel);
                    ChatRooms.RemoveAt(index);
                    ChatRooms.Insert(index, new ChatRoomViewModel(CurrentChatRoom) { IsSelected = true });
                }
                
                OnPropertyChanged(nameof(CurrentChatRoom));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message in chat room {ChatRoomId}", CurrentChatRoom?.Id);
            IsAIResponding = false;
        }
        finally
        {
            IsSending = false;
        }
    }

    private async Task DeleteChatRoomWithConfirmationAsync(ChatRoomViewModel? chatRoomViewModel)
    {
        if (chatRoomViewModel == null) return;

        // Raise event to show confirmation dialog
        DeleteConfirmationRequested?.Invoke(this, chatRoomViewModel);
    }

    private async Task RenameChatRoomAsync(ChatRoomViewModel? roomViewModel)
    {
        if (roomViewModel == null) return;

        // Load the room first if it's not the current one
        if (CurrentChatRoom?.Id != roomViewModel.Id)
        {
            await LoadChatRoomAsync(roomViewModel);
        }

        // Raise event to show rename dialog
        RenameRoomRequested?.Invoke(this, roomViewModel.ChatRoom);
    }

    public async Task UpdateChatRoomNameAsync(string newName)
    {
        if (CurrentChatRoom == null || string.IsNullOrWhiteSpace(newName)) return;

        try
        {
            CurrentChatRoom.Name = newName.Trim();
            // Update in service (this will update the database)
            await _chatService.GenerateChatTitleAsync(CurrentChatRoom.Id, newName);
            
            // Update in UI
            var roomViewModel = ChatRooms.FirstOrDefault(r => r.Id == CurrentChatRoom.Id);
            if (roomViewModel != null)
            {
                var index = ChatRooms.IndexOf(roomViewModel);
                ChatRooms.RemoveAt(index);
                ChatRooms.Insert(index, new ChatRoomViewModel(CurrentChatRoom) { IsSelected = true });
            }
            
            OnPropertyChanged(nameof(CurrentChatRoomName));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error renaming chat room {ChatRoomId}", CurrentChatRoom.Id);
        }
    }

    public event EventHandler<ChatRoomViewModel>? DeleteConfirmationRequested;

    public async Task DeleteChatRoomAsync(ChatRoomViewModel? chatRoomViewModel)
    {
        if (chatRoomViewModel == null) return;

        try
        {
            await _chatService.DeleteChatRoomAsync(chatRoomViewModel.Id);
            _allChatRooms.Remove(chatRoomViewModel);
            ChatRooms.Remove(chatRoomViewModel);
            
            if (CurrentChatRoom?.Id == chatRoomViewModel.Id)
            {
                var nextRoom = ChatRooms.FirstOrDefault();
                if (nextRoom != null)
                {
                    await LoadChatRoomAsync(nextRoom);
                }
                else
                {
                    StartNewChat();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting chat room {ChatRoomId}", chatRoomViewModel.Id);
        }
    }

    private bool CanSendMessage()
    {
        // Can only send if we have a patient ID (either from new chat or loaded room)
        var hasPatientId = !string.IsNullOrWhiteSpace(_currentPatientId) || CurrentChatRoom != null;
        return hasPatientId && !IsSending && !IsAIResponding && !string.IsNullOrWhiteSpace(MessageText);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
