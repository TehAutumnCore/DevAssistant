using Markdig;
using System.Text.RegularExpressions;

namespace DevAssistant.Helpers
{
    public static class MarkdownFormatter
    {
        public static string ToDisplayText(string markdown)
        {
            if (string.IsNullOrWhiteSpace(markdown))
                return string.Empty;

            // Convert Markdown to plain text (Markdig)
            var text = Markdown.ToPlainText(markdown);

            // Re-wrap code fences in simple “Code:” formatting
            text = Regex.Replace(text, @"(?<=\n|^)```(.*?)```", "\nCode:\n$1\n", RegexOptions.Singleline);

            return text.Trim();
        }
    }
}
