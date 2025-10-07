using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using DevAssistant.Helpers; // make sure this folder exists

namespace DevAssistant.Services
{
    public class LlmService
    {
        private readonly AzureOpenAIClient _client;
        private readonly string _deploymentName;

        public LlmService()
        {
            var config = new ConfigurationBuilder()
                .AddUserSecrets<App>()
                .Build();

            var endpoint = config["AzureOpenAI:Endpoint"];
            var apiKey = config["AzureOpenAI:ApiKey"];
            _deploymentName = config["AzureOpenAI:DeploymentName"] ?? "gpt-4o-mini";

            if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("Missing Azure OpenAI credentials in user secrets.");

            _client = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));
        }

        public async Task<string> GetResponseAsync(string userInput)
        {
            try
            {
                var chatClient = _client.GetChatClient(_deploymentName);

                var response = await chatClient.CompleteChatAsync(
                    new ChatMessage[]
                    {
                new UserChatMessage(userInput)
                    });

                var text = response.Value.Content.FirstOrDefault()?.Text?.Trim();

                Console.WriteLine($"[LLM RAW RESPONSE]: {text}");

                return string.IsNullOrWhiteSpace(text)
                    ? "[No response received from the model.]"
                    : text;
            }
            catch (Exception ex)
            {
                return $"[Error: {ex.Message}]";
            }
        }
    }
}
