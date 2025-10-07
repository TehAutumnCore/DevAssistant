using Markdig;

namespace DevAssistant.Helpers
{
    public static class MarkdownToHtml
    {
        public static string Convert(string markdown)
        {
            if (string.IsNullOrWhiteSpace(markdown))
                return "<p><i>(No content)</i></p>";

            string html = Markdown.ToHtml(markdown);

            // Improved color scheme for better readability and contrast
            return $@"
    <!DOCTYPE html>
    <html>
    <head>
    <meta charset='utf-8'>
    <style>
        body {{
            font-family: 'Segoe UI', sans-serif;
            color: #22272e;
            background-color: #f6f8fa;
            margin: 0;
            padding: 16px;
            word-wrap: break-word;
        }}
        pre {{
            background-color: #282c34;
            color: #dcdcdc;
            border-radius: 6px;
            padding: 12px;
            overflow-x: auto;
            font-family: 'Consolas', monospace;
            white-space: pre-wrap;
            margin: 1em 0;
        }}
        code {{
            background-color: #f6f8fa;
            color: #cf222e;
            border-radius: 4px;
            padding: 2px 6px;
            font-family: 'Consolas', monospace;
            font-size: 95%;
        }}
        pre code {{
            background: none;
            color: inherit;
            padding: 0;
            font-size: 100%;
        }}
        a {{
            color: #0969da;
            text-decoration: underline;
        }}
        h1, h2, h3, h4, h5, h6 {{
            color: #1a1a1a;
            margin-top: 1.2em;
            margin-bottom: 0.5em;
        }}
        blockquote {{
            color: #6a737d;
            border-left: 4px solid #d0d7de;
            padding-left: 1em;
            margin: 1em 0;
            background: #f6f8fa;
        }}
        table {{
            border-collapse: collapse;
            width: 100%;
            margin: 1em 0;
        }}
        th, td {{
            border: 1px solid #d0d7de;
            padding: 6px 13px;
        }}
        th {{
            background-color: #f3f4f6;
            font-weight: bold;
        }}
        ul, ol {{
            margin: 0.5em 0 0.5em 2em;
        }}
    </style>
    </head>
    <body>
    {html}
    </body>
    </html>";
        }
    }
}
