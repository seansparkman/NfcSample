using Plugin.NFC.Hosting;

namespace NfcSample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseNfc();

        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}
