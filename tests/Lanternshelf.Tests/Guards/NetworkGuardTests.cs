namespace Lanternshelf.Tests.Guards;

// Asks AO3 for nothing: the app takes in files the owner downloaded and never fetches. The update check is the
// only network code. Its file doesn't exist yet; M6 adds it.
public sealed class NetworkGuardTests
{
    private static readonly string[] Allowed =
    [
        "src/Lanternshelf.Desktop/Updates/Updater.cs",
    ];

    private static readonly Ban[] Apis =
    [
        new("System.Net", @"\bSystem\.Net\b"),
        // System.Net.Http is an implicit using, so these need no using line.
        new("HTTP client", @"\b(?:HttpClient|HttpMessage|DelegatingHandler)\w*|\b\w*HttpHandler\b"),
        new("WebRequest or WebClient", @"\b\w*(?:WebRequest|WebClient)\b"),
        new("socket", @"\b\w*Socket\w*"),
        new("TCP or UDP", @"\b\w*(?:Tcp|Udp)[A-Z]\w*"),
        new("DNS", @"\bDns\w*"),
        new("network stream", @"\b(?:NetworkStream|SslStream)\b"),
        // A child process can open a URL or run curl.
        new("process", @"\bProcess(?:StartInfo)?\b|\bShellExecute\w*"),
        new("URL opener", @"\bI?Launcher\b|\bLaunch\w*Async\b|\bHyperlinkButton\b|\bNavigateUri\b"),
        new("web view", @"\b\w*WebView\w*"),
        // Native code can call WinHTTP or ShellExecute where this scan can't see it.
        new("native interop", @"\b(?:DllImport|LibraryImport|NativeLibrary|ComImport)\b"),
        new("Velopack update check", @"\bUpdateManager\b|\bVelopack\.Sources\b"),
    ];

    internal static IEnumerable<Hit> Scan(string file, string text) =>
        Allowed.Contains(file) ? [] : Repo.Scan(file, text, Apis);

    [Fact]
    public void Only_the_updater_uses_the_network() =>
        Assert.Empty(Repo.SourceFiles("src").SelectMany(file => Scan(file, Repo.Read(file))));

    [Theory]
    [InlineData("var client = new HttpClient();")]
    [InlineData("using System.Net.Http;")]
    [InlineData("new TcpClient(host, 443)")]
    [InlineData("Process.Start(url);")]
    [InlineData("await launcher.LaunchUriAsync(uri);")]
    [InlineData("<WebView Source=\"x\" />")]
    [InlineData("[DllImport(\"winhttp\")]")]
    [InlineData("new UpdateManager(source)")]
    public void The_scan_catches_network_code_outside_the_updater(string line) =>
        Assert.NotEmpty(Scan("src/Lanternshelf.Desktop/Views/Planted.cs", line));

    [Fact]
    public void The_updater_is_the_only_exception()
    {
        Assert.Empty(Scan("src/Lanternshelf.Desktop/Updates/Updater.cs", "new HttpClient()"));
        Assert.NotEmpty(Scan("src/Lanternshelf.Core/Ao3/Ao3Client.cs", "new HttpClient()"));
    }
}
