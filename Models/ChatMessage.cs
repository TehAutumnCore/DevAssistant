using DevAssistant.Helpers;

namespace DevAssistant.Models
{
    public class ChatMessage
    {
        public string Content { get; set; } = string.Empty;
        public bool IsUser { get; set; }

        // Converts AI Markdown to HTML for WebView rendering
        public string HtmlContent =>
            IsUser ? Content : MarkdownToHtml.Convert(Content);
    }
}