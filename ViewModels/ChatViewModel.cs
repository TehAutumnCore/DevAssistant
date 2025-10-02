using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DevAssistant.Models;

namespace DevAssistant.ViewModels;

public partial class ChatViewModel : ObservableObject
{
    public ObservableCollection<ChatMessage> Messages { get; } = new();

    [ObservableProperty]
    private string currentInput = string.Empty;

    public ChatViewModel()
    {
    }

    [RelayCommand]
    private void SendMessage()
    {
        if (string.IsNullOrWhiteSpace(CurrentInput))
            return;

        Messages.Add(new ChatMessage
        {
            Content = CurrentInput,
            IsUser = true
        });

        // clears input automatically (UI updates instantly)
        CurrentInput = string.Empty;
    }
}
