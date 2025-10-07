using DevAssistant.ViewModels;

namespace DevAssistant;

public partial class MainPage : ContentPage
{
    public MainPage(ChatViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    private void Entry_Completed(object sender, EventArgs e)
    {
        if (BindingContext is ChatViewModel vm)
        {
            if (vm.SendMessageCommand.CanExecute(null))
                vm.SendMessageCommand.Execute(null);
        }
    }
    private async void OnWebViewNavigated(object sender, WebNavigatedEventArgs e)
{
    if (sender is WebView webView)
    {
        try
        {
            // Evaluate JS to get the rendered content height
            string js = "document.body.scrollHeight.toString()";
            string? result = await webView.EvaluateJavaScriptAsync(js);

            // Clean up possible quotes in returned value
            result = result?.Replace("\"", "").Trim();

            if (double.TryParse(result, out double height) && height > 0)
            {
                // Add a little padding for breathing room
                webView.HeightRequest = height + 20;
            }
            else
            {
                webView.HeightRequest = 300; // fallback
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WebView resize error] {ex.Message}");
            webView.HeightRequest = 300; // fallback if anything fails
        }
    }
}
}
