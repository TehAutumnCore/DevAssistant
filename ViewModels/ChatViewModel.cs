using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DevAssistant.Models;
using DevAssistant.Services;
using Azure.AI.OpenAI;
using OpenAI.Chat; // for UserChatMessage, SystemChatMessage, AssistantChatMessage

namespace DevAssistant.ViewModels
{
    public partial class ChatViewModel : ObservableObject
    {
        private readonly LlmService _llm;

        [ObservableProperty]
        private string currentInput = string.Empty;

        public ObservableCollection<DevAssistant.Models.ChatMessage> Messages { get; } = new();

        public IAsyncRelayCommand SendMessageCommand { get; }

        public ChatViewModel(LlmService llm)
        {
            _llm = llm;
            SendMessageCommand = new AsyncRelayCommand(OnSendMessageAsync);
        }

        private async Task OnSendMessageAsync()
        {
            if (string.IsNullOrWhiteSpace(CurrentInput))
                return;

            string message = CurrentInput.Trim();

            // Add user message to local model
            Messages.Add(new DevAssistant.Models.ChatMessage { Content = message, IsUser = true });
            CurrentInput = string.Empty;

            try
            {
                // Build full conversation
                var conversation = new List<OpenAI.Chat.ChatMessage>
                {
                    new SystemChatMessage("You are DevAssistant, an AI specialized in .NET, C#, and software development. Prefer C# examples by default.")
                };

                // Add chat history
                conversation.AddRange(
                    Messages.Select<DevAssistant.Models.ChatMessage, OpenAI.Chat.ChatMessage>(m =>
                        m.IsUser
                            ? new UserChatMessage(m.Content)
                            : new AssistantChatMessage(m.Content)
                    )
                );


                var response = await _llm.GetResponseAsync(message);
                Messages.Add(new DevAssistant.Models.ChatMessage { Content = response, IsUser = false });
            }
            catch (Exception ex)
            {
                Messages.Add(new DevAssistant.Models.ChatMessage
                {
                    Content = $"[Error: {ex.Message}]",
                    IsUser = false
                });
            }
        }
    }
}
