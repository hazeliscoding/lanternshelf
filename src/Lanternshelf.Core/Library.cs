using System.Globalization;
using System.Text.RegularExpressions;

namespace Lanternshelf.Core;

public enum Taken
{
    NotADownload,
    Added,
    Updated,
    KeptAsVersion,
    AlreadyHere,
}

/// <summary>The library folder: a copy of each work in Works, and its earlier or shorter downloads in Versions.</summary>
public sealed class Library(string folder)
{
    public string Works { get; } = Directory.CreateDirectory(Path.Combine(folder, "Works")).FullName;

    public string Versions { get; } = Directory.CreateDirectory(Path.Combine(folder, "Versions")).FullName;

    /// <summary>Moves a download into the library. A file that isn't an AO3 download is left where it is.</summary>
    public Taken TakeIn(string file)
    {
        file = Path.GetFullPath(file);
        // The watched folder holds anything. The longest works are a few megabytes; a huge file is never read into memory.
        if (new FileInfo(file).Length > 100 * 1024 * 1024)
        {
            return Taken.NotADownload;
        }

        var html = File.ReadAllText(file);
        if (Download.Read(html) is not { } download)
        {
            return Taken.NotADownload;
        }

        // AO3 names the file after the title alone. The browser adds " (1)" to a second download; the work's number replaces it.
        var name = $"{Regex.Replace(Path.GetFileNameWithoutExtension(file), @" \(\d+\)$", "")} ({download.WorkId})";
        var copy = Path.Combine(Works, name + ".html");
        var old = Directory.EnumerateFiles(Works, $"* ({download.WorkId}).html").FirstOrDefault(found => !Same(found, file));
        if (old is null)
        {
            return Place(file, copy) ? Taken.Added : Taken.AlreadyHere;
        }

        var kept = File.ReadAllText(old);
        if (kept == html)
        {
            File.Delete(file);
            return Taken.AlreadyHere;
        }

        // Never replace a saved work with less: a shorter download goes beside the copy, not over it.
        if (Download.Read(kept) is { } before && (download.Chapters < before.Chapters || download.Words < before.Words))
        {
            Place(file, Version(name, file));
            return Taken.KeptAsVersion;
        }

        // The old copy is duplicated into Versions before anything replaces it, so a crash at any point leaves it whole.
        File.Copy(old, Version(Path.GetFileNameWithoutExtension(old), old));
        Place(file, copy);
        if (!Same(old, copy))
        {
            File.Delete(old);
        }

        return Taken.Updated;
    }

    private string Version(string name, string file)
    {
        var stamp = File.GetLastWriteTime(file).ToString("yyyy-MM-dd HHmmss", CultureInfo.InvariantCulture);
        var path = Path.Combine(Versions, $"{name} {stamp}.html");
        for (var n = 2; File.Exists(path); n++)
        {
            path = Path.Combine(Versions, $"{name} {stamp} ({n}).html");
        }

        return path;
    }

    // Written under a temporary name, checked, then renamed: a reader never sees half a file. The source goes last.
    private static bool Place(string source, string destination)
    {
        if (Same(source, destination))
        {
            return false;
        }

        var temporary = destination + ".tmp";
        File.Copy(source, temporary, overwrite: true);
        if (new FileInfo(temporary).Length != new FileInfo(source).Length)
        {
            throw new IOException($"The copy of {source} came out a different size.");
        }

        File.Move(temporary, destination, overwrite: true);
        File.Delete(source);
        return true;
    }

    private static bool Same(string one, string other) =>
        string.Equals(Path.GetFullPath(one), Path.GetFullPath(other), StringComparison.OrdinalIgnoreCase);
}
