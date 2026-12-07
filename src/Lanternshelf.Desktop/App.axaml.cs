using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Lanternshelf.Core;
using Lanternshelf.Desktop.Views;

namespace Lanternshelf.Desktop;

public partial class App : Application
{
    private IClassicDesktopStyleApplicationLifetime? _desktop;
    private MainWindow? _window;
    private Intake? _intake;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            _desktop = desktop;
            // Closing the window hides it; only Quit in the tray menu ends the app.
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            // shortcut: the library folder comes from an environment variable and Downloads from its usual place; Settings (M4) replaces both.
            // Read from the user's own settings too: a program started from an older terminal doesn't see a variable set since.
            var library = new Library(Environment.GetEnvironmentVariable("LANTERNSHELF_LIBRARY")
                ?? Environment.GetEnvironmentVariable("LANTERNSHELF_LIBRARY", EnvironmentVariableTarget.User)
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Lanternshelf"));
            var downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            _intake = Directory.Exists(downloads) ? new Intake(library, downloads) : null;
            // A download saved by hand straight into Works gets its number too.
            Task.Run(() => Intake.Scan(library, library.Works));
            _window = new MainWindow { Library = library };
            _window.Show();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void OnTrayClicked(object? sender, EventArgs e) => _window?.Toggle();

    private void OnOpen(object? sender, EventArgs e) => _window?.Open();

    private void OnQuit(object? sender, EventArgs e)
    {
        _intake?.Dispose();
        _window?.Quit();
        _desktop?.Shutdown();
    }
}
