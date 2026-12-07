namespace Lanternshelf.Core;

/// <summary>Watches a folder, such as Downloads, and takes each AO3 download in it into the library.</summary>
public sealed class Intake : IDisposable
{
    private readonly Library _library;
    private readonly string _watched;
    private readonly FileSystemWatcher _watcher;
    private readonly Timer _timer;
    private readonly Lock _scanning = new();

    public Intake(Library library, string watched)
    {
        _library = library;
        _watched = watched;
        _timer = new Timer(_ => Scan());
        _watcher = new FileSystemWatcher(watched, "*.html");
        // A browser writes under a temporary name and renames at the end, so wait a moment and look at the whole folder.
        _watcher.Created += (_, _) => Soon();
        _watcher.Renamed += (_, _) => Soon();
        _watcher.Changed += (_, _) => Soon();
        _watcher.EnableRaisingEvents = true;
        // Whatever was downloaded while the app was closed.
        _timer.Change(0, Timeout.Infinite);
    }

    /// <summary>Takes in every AO3 download in a folder.</summary>
    public static void Scan(Library library, string folder)
    {
        try
        {
            TakeIn(library, Directory.EnumerateFiles(folder, "*.html"));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The folder is gone or unreadable right now. The next event tries again.
        }
    }

    /// <summary>Takes in each file that is an AO3 download. One that can't be read yet is skipped, not fatal.</summary>
    public static void TakeIn(Library? library, IEnumerable<string> files)
    {
        foreach (var file in files)
        {
            try
            {
                library?.TakeIn(file);
            }
#pragma warning disable CA1031 // This runs on a timer in a tray app: one file that can't be taken in must not end the process, now or at every start.
            catch (Exception)
#pragma warning restore CA1031
            {
                // shortcut: a file still being written waits for the next event in the folder; add a timed retry if downloads get stuck.
            }
        }
    }

    private void Scan()
    {
        lock (_scanning)
        {
            Scan(_library, _watched);
        }
    }

    public void Dispose()
    {
        _watcher.Dispose();
        _timer.Dispose();
    }

    private void Soon() => _timer.Change(1000, Timeout.Infinite);
}
