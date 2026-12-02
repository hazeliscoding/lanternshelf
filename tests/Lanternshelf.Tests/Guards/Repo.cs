using System.Text.Json;
using System.Text.RegularExpressions;

namespace Lanternshelf.Tests.Guards;

internal sealed record Ban(string Name, Regex Pattern)
{
    public Ban(string name, string pattern) : this(name, new Regex(pattern)) { }
}

internal sealed record Hit(string File, int Line, string Name)
{
    public override string ToString() => $"{File}:{Line}  {Name}";
}

internal static class Repo
{
    public static string Root { get; } = FindRoot();

    private static string FindRoot()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "Lanternshelf.slnx")))
            {
                return folder.FullName;
            }
        }

        throw new InvalidOperationException($"No Lanternshelf.slnx above {AppContext.BaseDirectory}.");
    }

    /// <summary>Source and project files under a folder, as repo-relative paths with forward slashes.</summary>
    public static IEnumerable<string> SourceFiles(string folder) =>
        Directory.EnumerateFiles(Path.Combine(Root, folder), "*", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(Root, file).Replace('\\', '/'))
            .Where(file => Path.GetExtension(file) is ".cs" or ".axaml" or ".csproj" && !file.Split('/').Any(part => part is "bin" or "obj"))
            .Order(StringComparer.Ordinal);

    public static string Read(string file) => File.ReadAllText(Path.Combine(Root, file));

    /// <summary>The names of every package and project a project restores, its dependencies' dependencies included.</summary>
    public static List<string> Restored(string project)
    {
        var path = Path.Combine(Root, project, "obj", "project.assets.json");
        using var assets = JsonDocument.Parse(File.ReadAllText(path));
        return [.. assets.RootElement.GetProperty("libraries").EnumerateObject().Select(library => library.Name[..library.Name.IndexOf('/')])];
    }

    // Comments and strings count too. Skipping them takes a lexer for every C# string form, and a slip there would
    // hide code; a false positive only costs a reworded comment.
    public static IEnumerable<Hit> Scan(string file, string text, IEnumerable<Ban> bans) =>
        bans.SelectMany(ban => ban.Pattern.Matches(text).Select(match => new Hit(file, text.AsSpan(0, match.Index).Count('\n') + 1, ban.Name)))
            .OrderBy(hit => hit.Line);
}
