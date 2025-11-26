using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using MedicalChatBot.Domain.Entities;
using MedicalChatBot.UI.ViewModels;
using MedicalChatBot.UI.Services;

namespace MedicalChatBot.UI.Views;

public partial class ChatWindow : Window
{
    private ScrollViewer? _messagesScrollViewer;

    public ChatWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    public ChatWindow(ChatViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        // Find the ScrollViewer
        _messagesScrollViewer = this.FindControl<ScrollViewer>("MessagesScrollViewer");
        
        // Find and setup MessageTextBox with focus events
        var messageTextBox = this.FindControl<TextBox>("MessageTextBox");
        if (messageTextBox != null)
        {
            messageTextBox.GotFocus += MessageTextBox_GotFocus;
            messageTextBox.LostFocus += MessageTextBox_LostFocus;
        }
        
        // Set current language in ComboBox
        var languageComboBox = this.FindControl<ComboBox>("LanguageComboBox");
        if (languageComboBox != null)
        {
            var currentLanguage = Services.LocalizationService.Instance.CurrentLanguage;
            foreach (var item in languageComboBox.Items)
            {
                if (item is ComboBoxItem comboBoxItem && comboBoxItem.Tag?.ToString() == currentLanguage)
                {
                    languageComboBox.SelectedItem = comboBoxItem;
                    break;
                }
            }
        }
        
        // Subscribe to Messages collection changes
        if (DataContext is ChatViewModel viewModel)
        {
            viewModel.Messages.CollectionChanged += Messages_CollectionChanged;
            viewModel.PropertyChanged += ViewModel_PropertyChanged;
            viewModel.DeleteConfirmationRequested += ViewModel_DeleteConfirmationRequested;
            viewModel.RenameRoomRequested += ViewModel_RenameRoomRequested;
            viewModel.NewChatWithPatientIdRequested += ViewModel_NewChatWithPatientIdRequested;
            viewModel.DuplicatePatientIdDetected += ViewModel_DuplicatePatientIdDetected;
            
            // Trigger initial patient ID dialog if needed (after UI is fully loaded)
            Dispatcher.UIThread.Post(async () =>
            {
                if (viewModel.ChatRooms.Count == 0)
                {
                    var patientId = await ShowPatientIdDialogAsync();
                    if (!string.IsNullOrWhiteSpace(patientId))
                    {
                        // Check for duplicates and get user confirmation if needed
                        var shouldCreate = await viewModel.CheckDuplicatePatientIdAsync(patientId);
                        if (shouldCreate)
                        {
                            viewModel.StartNewChatWithPatientId(patientId);
                        }
                    }
                }
            }, DispatcherPriority.Background);
        }
    }

    private async void ViewModel_DeleteConfirmationRequested(object? sender, ChatRoomViewModel room)
    {
        var title = Services.LocalizationService.Instance["Dialog.DeleteConfirmTitle"];
        var message = string.Format(Services.LocalizationService.Instance["Dialog.DeleteConfirmMessage"], room.Name);
        
        var confirmed = await ShowConfirmationDialog(title, message);
        
        if (confirmed && DataContext is ChatViewModel viewModel)
        {
            await viewModel.DeleteChatRoomAsync(room);
        }
    }

    private async void ViewModel_RenameRoomRequested(object? sender, ChatRoom room)
    {
        await ShowRenameDialogAsync(room);
    }

    private async void ViewModel_NewChatWithPatientIdRequested(object? sender, EventArgs e)
    {
        var patientId = await ShowPatientIdDialogAsync();
        if (!string.IsNullOrWhiteSpace(patientId) && DataContext is ChatViewModel viewModel)
        {
            // Check for duplicates and get user confirmation if needed
            var shouldCreate = await viewModel.CheckDuplicatePatientIdAsync(patientId);
            if (shouldCreate)
            {
                viewModel.StartNewChatWithPatientId(patientId);
            }
        }
    }

    private async void ViewModel_DuplicatePatientIdDetected(object? sender, ChatViewModel.DuplicatePatientIdEventArgs e)
    {
        var confirmed = await ShowDuplicatePatientIdDialogAsync(e.PatientId, e.ExistingRooms);
        e.CompletionSource.SetResult(confirmed);
    }

    private async System.Threading.Tasks.Task<bool> ShowDuplicatePatientIdDialogAsync(string patientId, List<ChatRoomViewModel> existingRooms)
    {
        var dialog = new Window
        {
            Title = Services.LocalizationService.Instance.CurrentLanguage == "ja" ? "患者ID重複" : "Duplicate Patient ID",
            Width = 500,
            Height = 400,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };

        bool result = false;
        var panel = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 15
        };

        // Warning message
        panel.Children.Add(new TextBlock
        {
            Text = Services.LocalizationService.Instance.CurrentLanguage == "ja"
                ? $"患者ID「{patientId}」は既に以下のチャットルームで使用されています："
                : $"Patient ID \"{patientId}\" is already used in the following chat rooms:",
            FontSize = 14,
            FontWeight = Avalonia.Media.FontWeight.SemiBold,
            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
            Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#FF9800"))
        });

        // List of existing rooms
        var scrollViewer = new ScrollViewer
        {
            MaxHeight = 150,
            Margin = new Thickness(0, 10, 0, 10)
        };

        var roomsList = new StackPanel { Spacing = 8 };
        foreach (var room in existingRooms)
        {
            var roomPanel = new Border
            {
                Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#F5F5F5")),
                CornerRadius = new Avalonia.CornerRadius(8),
                Padding = new Thickness(12, 8)
            };

            var roomInfo = new StackPanel { Spacing = 4 };
            roomInfo.Children.Add(new TextBlock
            {
                Text = room.Name,
                FontWeight = Avalonia.Media.FontWeight.SemiBold,
                FontSize = 13
            });
            roomInfo.Children.Add(new TextBlock
            {
                Text = $"更新: {room.UpdatedAt:yyyy/MM/dd HH:mm}",
                FontSize = 11,
                Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#666666"))
            });

            roomPanel.Child = roomInfo;
            roomsList.Children.Add(roomPanel);
        }
        scrollViewer.Content = roomsList;
        panel.Children.Add(scrollViewer);

        // Confirmation message
        panel.Children.Add(new TextBlock
        {
            Text = Services.LocalizationService.Instance.CurrentLanguage == "ja"
                ? "それでも新しいチャットルームを作成しますか？"
                : "Do you still want to create a new chat room?",
            FontSize = 14,
            TextWrapping = Avalonia.Media.TextWrapping.Wrap
        });

        // Buttons
        var buttonPanel = new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
            Spacing = 10,
            Margin = new Thickness(0, 10, 0, 0)
        };

        var cancelButton = new Button
        {
            Content = Services.LocalizationService.Instance.CurrentLanguage == "ja" ? "キャンセル" : "Cancel",
            Width = 120,
            Padding = new Thickness(16, 10)
        };
        cancelButton.Click += (s, e) => { result = false; dialog.Close(); };

        var createButton = new Button
        {
            Content = Services.LocalizationService.Instance.CurrentLanguage == "ja" ? "新規作成" : "Create New",
            Width = 120,
            Padding = new Thickness(16, 10),
            Classes = { "accent" }
        };
        createButton.Click += (s, e) => { result = true; dialog.Close(); };

        buttonPanel.Children.Add(cancelButton);
        buttonPanel.Children.Add(createButton);
        panel.Children.Add(buttonPanel);

        dialog.Content = panel;
        await dialog.ShowDialog(this);

        return result;
    }

    private async System.Threading.Tasks.Task<string?> ShowPatientIdDialogAsync()
    {
        var dialog = new Window
        {
            Title = Services.LocalizationService.Instance.CurrentLanguage == "ja" ? "患者ID入力" : "Enter Patient ID",
            Width = 400,
            Height = 200,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };

        string? result = null;
        var panel = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 15
        };

        panel.Children.Add(new TextBlock
        {
            Text = Services.LocalizationService.Instance.CurrentLanguage == "ja" 
                ? "患者IDを入力してください:" 
                : "Please enter Patient ID:",
            FontSize = 14
        });

        var textBox = new TextBox
        {
            Watermark = Services.LocalizationService.Instance.CurrentLanguage == "ja" ? "例: P12345" : "e.g., P12345"
        };
        panel.Children.Add(textBox);

        var buttonPanel = new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
            Spacing = 10,
            Margin = new Thickness(0, 10, 0, 0)
        };

        var cancelButton = new Button
        {
            Content = Services.LocalizationService.Instance["Common.Cancel"],
            Width = 100,
            Padding = new Thickness(16, 10)
        };
        cancelButton.Click += (s, e) => dialog.Close();

        var okButton = new Button
        {
            Content = Services.LocalizationService.Instance["Common.OK"],
            Width = 100,
            Padding = new Thickness(16, 10),
            Classes = { "primary" }
        };
        okButton.Click += (s, e) =>
        {
            result = textBox.Text;
            dialog.Close();
        };

        buttonPanel.Children.Add(cancelButton);
        buttonPanel.Children.Add(okButton);
        panel.Children.Add(buttonPanel);

        dialog.Content = panel;
        await dialog.ShowDialog(this);
        
        return result;
    }

    private async System.Threading.Tasks.Task ShowRenameDialogAsync(ChatRoom room)
    {
        var dialog = new Window
        {
            Title = Services.LocalizationService.Instance["Dialog.RenameTitle"],
            Width = 400,
            Height = 200,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };

        var panel = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 15
        };

        panel.Children.Add(new TextBlock
        {
            Text = Services.LocalizationService.Instance["Dialog.RenamePrompt"],
            FontSize = 14
        });

        var textBox = new TextBox
        {
            Text = room.Name,
            Watermark = room.Name
        };
        panel.Children.Add(textBox);

        var buttonPanel = new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
            Spacing = 10,
            Margin = new Thickness(0, 10, 0, 0)
        };

        var cancelButton = new Button
        {
            Content = Services.LocalizationService.Instance["Common.Cancel"],
            Width = 100,
            Padding = new Thickness(16, 10)
        };
        cancelButton.Click += (s, e) => dialog.Close();

        var okButton = new Button
        {
            Content = Services.LocalizationService.Instance["Common.OK"],
            Width = 100,
            Padding = new Thickness(16, 10),
            Classes = { "primary" }
        };
        okButton.Click += async (s, e) =>
        {
            if (!string.IsNullOrWhiteSpace(textBox.Text) && DataContext is ChatViewModel viewModel)
            {
                await viewModel.UpdateChatRoomNameAsync(textBox.Text);
            }
            dialog.Close();
        };

        buttonPanel.Children.Add(cancelButton);
        buttonPanel.Children.Add(okButton);
        panel.Children.Add(buttonPanel);

        dialog.Content = panel;
        await dialog.ShowDialog(this);
    }

    private async System.Threading.Tasks.Task ConfirmAndDeleteChatRoomAsync(MedicalChatBot.UI.ViewModels.ChatRoomViewModel? room)
    {
        if (room == null || DataContext is not ChatViewModel viewModel) return;

        var confirmMessage = Services.LocalizationService.Instance.CurrentLanguage == "ja"
            ? $"「{room.Name}」を削除してもよろしいですか？"
            : $"Are you sure you want to delete \"{room.Name}\"?";
        
        var confirmTitle = Services.LocalizationService.Instance.CurrentLanguage == "ja"
            ? "削除の確認"
            : "Confirm Deletion";

        // Simple confirmation using Avalonia's built-in dialog
        var result = await ShowConfirmationDialog(confirmTitle, confirmMessage);
        
        if (result)
        {
            try
            {
                await viewModel.DeleteChatRoomAsync(room);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting chat room: {ex.Message}");
            }
        }
    }

    private async System.Threading.Tasks.Task<bool> ShowConfirmationDialog(string title, string message)
    {
        var dialog = new Window
        {
            Title = title,
            Width = 400,
            Height = 200,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };

        var result = false;
        var panel = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 20
        };

        panel.Children.Add(new TextBlock
        {
            Text = message,
            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
            FontSize = 14
        });

        var buttonPanel = new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
            Spacing = 10
        };

        var noButton = new Button
        {
            Content = Services.LocalizationService.Instance["Common.No"],
            Width = 100,
            Padding = new Thickness(16, 10)
        };
        noButton.Click += (s, e) => { result = false; dialog.Close(); };

        var yesButton = new Button
        {
            Content = Services.LocalizationService.Instance["Common.Yes"],
            Width = 100,
            Padding = new Thickness(16, 10),
            Classes = { "accent" }
        };
        yesButton.Click += (s, e) => { result = true; dialog.Close(); };

        buttonPanel.Children.Add(noButton);
        buttonPanel.Children.Add(yesButton);
        panel.Children.Add(buttonPanel);

        dialog.Content = panel;
        await dialog.ShowDialog(this);
        
        return result;
    }

    private void Messages_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // Scroll to bottom when new messages are added
        if (e.Action == NotifyCollectionChangedAction.Add)
        {
            ScrollToBottom();
        }
    }

    private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        // Scroll when message content is updated (streaming)
        if (e.PropertyName == "Messages")
        {
            ScrollToBottom();
        }
    }

    private void ScrollToBottom()
    {
        if (_messagesScrollViewer != null)
        {
            // Use multiple attempts with increasing delays to ensure scroll completes
            Dispatcher.UIThread.Post(async () =>
            {
                // First attempt - immediate
                _messagesScrollViewer.ScrollToEnd();
                
                // Second attempt - after layout with extra offset
                await System.Threading.Tasks.Task.Delay(50);
                var extent = _messagesScrollViewer.Extent.Height;
                var viewport = _messagesScrollViewer.Viewport.Height;
                var maxOffset = Math.Max(0, extent - viewport + 50); // Add extra 50px
                _messagesScrollViewer.Offset = new Avalonia.Vector(0, maxOffset);
                
                // Third attempt - after rendering
                await System.Threading.Tasks.Task.Delay(100);
                extent = _messagesScrollViewer.Extent.Height;
                viewport = _messagesScrollViewer.Viewport.Height;
                maxOffset = Math.Max(0, extent - viewport + 50);
                _messagesScrollViewer.Offset = new Avalonia.Vector(0, maxOffset);
                
                // Final attempt - ensure we're at the absolute bottom
                await System.Threading.Tasks.Task.Delay(200);
                extent = _messagesScrollViewer.Extent.Height;
                viewport = _messagesScrollViewer.Viewport.Height;
                maxOffset = Math.Max(0, extent - viewport + 50);
                _messagesScrollViewer.Offset = new Avalonia.Vector(0, maxOffset);
            }, DispatcherPriority.Background);
        }
    }

    private void MessageTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && !e.KeyModifiers.HasFlag(KeyModifiers.Shift))
        {
            e.Handled = true;
            if (DataContext is ChatViewModel viewModel && viewModel.SendMessageCommand.CanExecute(null))
            {
                viewModel.SendMessageCommand.Execute(null);
            }
        }
    }

    private void MessageTextBox_GotFocus(object? sender, RoutedEventArgs e)
    {
        if (sender is TextBox textBox && string.IsNullOrEmpty(textBox.Text))
        {
            // Clear watermark by setting UseFloatingWatermark
            textBox.Watermark = "";
        }
    }

    private void MessageTextBox_LostFocus(object? sender, RoutedEventArgs e)
    {
        if (sender is TextBox textBox && string.IsNullOrEmpty(textBox.Text))
        {
            // Restore watermark
            textBox.Watermark = Services.LocalizationService.Instance["Chat.MessagePlaceholder"];
        }
    }

    private void MenuButton_Click(object? sender, RoutedEventArgs e)
    {
        // Flyout will open automatically, no need to do anything here
    }

    private void LanguageComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem selectedItem)
        {
            var selectedLanguage = selectedItem.Tag?.ToString();
            if (!string.IsNullOrEmpty(selectedLanguage) && selectedLanguage != Services.LocalizationService.Instance.CurrentLanguage)
            {
                Services.LocalizationService.Instance.CurrentLanguage = selectedLanguage;
                
                // Force UI update
                if (DataContext is ChatViewModel viewModel)
                {
                    viewModel.OnPropertyChanged(nameof(viewModel.CurrentChatRoomName));
                }
            }
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        // Unsubscribe from events
        if (DataContext is ChatViewModel viewModel)
        {
            viewModel.Messages.CollectionChanged -= Messages_CollectionChanged;
            viewModel.PropertyChanged -= ViewModel_PropertyChanged;
            viewModel.DeleteConfirmationRequested -= ViewModel_DeleteConfirmationRequested;
            viewModel.RenameRoomRequested -= ViewModel_RenameRoomRequested;
            viewModel.NewChatWithPatientIdRequested -= ViewModel_NewChatWithPatientIdRequested;
            viewModel.DuplicatePatientIdDetected -= ViewModel_DuplicatePatientIdDetected;
        }
        base.OnClosed(e);
    }
}