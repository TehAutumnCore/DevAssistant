using DevAssistant.Services;
using DevAssistant.ViewModels;
using Microsoft.Extensions.Configuration;

namespace DevAssistant;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Load user secrets (contains your AzureOpenAI endpoint, key, and deployment name)
        builder.Configuration.AddUserSecrets<App>();

        // ✅ Register application services
        builder.Services.AddSingleton<LlmService>();      // no parameters, reads from secrets.json
        builder.Services.AddSingleton<ChatViewModel>();   // depends on LlmService
        builder.Services.AddSingleton<MainPage>();        // depends on ChatViewModel

        return builder.Build();
    }
}