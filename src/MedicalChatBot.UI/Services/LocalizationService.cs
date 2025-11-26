using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace MedicalChatBot.UI.Services;

public class LocalizationService : INotifyPropertyChanged
{
    private static LocalizationService? _instance;
    private Dictionary<string, JsonElement> _strings = new();
    private string _currentLanguage = "ja";

    public static LocalizationService Instance => _instance ??= new LocalizationService();

    private LocalizationService()
    {
        LoadLanguage(_currentLanguage);
    }

    public string CurrentLanguage
    {
        get => _currentLanguage;
        set
        {
            if (_currentLanguage != value)
            {
                _currentLanguage = value;
                LoadLanguage(value);
                OnPropertyChanged();
                OnPropertyChanged("Item[]");
            }
        }
    }

    public string this[string key]
    {
        get
        {
            try
            {
                var keys = key.Split('.');
                var current = _strings;
                JsonElement element = default;

                foreach (var k in keys)
                {
                    if (current.TryGetValue(k, out element))
                    {
                        if (element.ValueKind == JsonValueKind.Object)
                        {
                            current = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(element.GetRawText()) ?? new();
                        }
                        else if (element.ValueKind == JsonValueKind.String)
                        {
                            return element.GetString() ?? key;
                        }
                    }
                    else
                    {
                        return key;
                    }
                }

                return element.ValueKind == JsonValueKind.String ? element.GetString() ?? key : key;
            }
            catch
            {
                return key;
            }
        }
    }

    private void LoadLanguage(string language)
    {
        try
        {
            var resourcePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", $"Strings.{language}.json");
            
            if (File.Exists(resourcePath))
            {
                var json = File.ReadAllText(resourcePath);
                _strings = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json) ?? new();
            }
            else
            {
                // Fallback to Japanese
                resourcePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Strings.ja.json");
                if (File.Exists(resourcePath))
                {
                    var json = File.ReadAllText(resourcePath);
                    _strings = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json) ?? new();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading language file: {ex.Message}");
            _strings = new();
        }
    }

    public void ToggleLanguage()
    {
        CurrentLanguage = CurrentLanguage == "ja" ? "en" : "ja";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
