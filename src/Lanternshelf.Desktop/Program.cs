using Avalonia;

namespace Lanternshelf.Desktop;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        // One tray app per user: a second would watch the same folder and race the first for each download.
        using var one = new Mutex(initiallyOwned: true, @"Local\Lanternshelf", out var first);
        return first ? BuildAvaloniaApp().StartWithClassicDesktopLifetime(args) : 0;
    }

    // Also used by the Avalonia designer.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
