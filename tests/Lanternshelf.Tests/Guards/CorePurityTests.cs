namespace Lanternshelf.Tests.Guards;

// Lanternshelf.Core holds saving, the request queue and the AO3 client, so they can be tested without a window.
public sealed class CorePurityTests
{
    private const string Core = "src/Lanternshelf.Core";

    private static readonly Ban[] Ui = [new("Avalonia", @"\bAvalonia\b"), new("Lanternshelf.Desktop", @"\bLanternshelf\.Desktop\b")];

    internal static IEnumerable<Hit> Scan(string file, string text) => Repo.Scan(file, text, Ui);

    internal static IEnumerable<string> Banned(IEnumerable<string> libraries) =>
        libraries.Where(name => name.StartsWith("Avalonia", StringComparison.OrdinalIgnoreCase) || name == "Lanternshelf.Desktop");

    [Fact]
    public void The_cores_source_and_project_never_name_the_UI() =>
        Assert.Empty(Repo.SourceFiles(Core).SelectMany(file => Scan(file, Repo.Read(file))));

    // Directory.Build.props, Directory.Packages.props or a package's own dependencies could still bring it in.
    [Fact]
    public void The_core_restores_no_UI() => Assert.Empty(Banned(Repo.Restored(Core)));

    [Theory]
    [InlineData("using Avalonia.Controls;")]
    [InlineData("""<PackageReference Include="Avalonia" />""")]
    [InlineData("""<ProjectReference Include="..\Lanternshelf.Desktop\Lanternshelf.Desktop.csproj" />""")]
    public void The_scan_catches_a_UI_reference(string line) => Assert.NotEmpty(Scan("src/Lanternshelf.Core/Planted.cs", line));

    [Fact]
    public void The_restore_check_catches_a_UI_package() =>
        Assert.Equal(["Avalonia.Skia", "Lanternshelf.Desktop"], Banned(["Avalonia.Skia", "Lanternshelf.Core", "Lanternshelf.Desktop"]));

    // The positive control for the restore check's input: the desktop app does restore Avalonia.
    [Fact]
    public void The_restore_check_reads_real_restores() => Assert.NotEmpty(Banned(Repo.Restored("src/Lanternshelf.Desktop")));
}
