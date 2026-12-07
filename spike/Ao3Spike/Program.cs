// M1's throwaway spike. Run by hand, by the owner:
//
//   dotnet run --project spike/Ao3Spike -- <work id>              signs in, reads one page of History, saves that work
//   dotnet run --project spike/Ao3Spike -- <work id> --signed-out  saves that work without signing in
//   dotnet run --project spike/Ao3Spike -- selftest                checks the parsing against invented pages, offline
//
// At most four requests, ten seconds apart, and it stops at the first answer that isn't a success: no retry.
// The password is read from the keyboard, sent once and never written anywhere. The session lives in memory
// and is gone when the run ends. artifacts/spike/ (git-ignored) gets the log and the saved work.
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

const string Site = "https://archiveofourown.org";
var wait = TimeSpan.FromSeconds(10);

if (args is ["selftest"])
{
    SelfTest();
    Console.WriteLine("selftest passed");
    return 0;
}

if (args.Length == 0 || !int.TryParse(args[0], CultureInfo.InvariantCulture, out var workId))
{
    Console.Error.WriteLine("Usage: Ao3Spike <work id> [--signed-out] | selftest");
    return 2;
}

var folder = Directory.CreateDirectory(Path.Combine("artifacts", "spike")).FullName;
var log = Path.Combine(folder, "requests.log");
using var http = new HttpClient(new HttpClientHandler { CookieContainer = new CookieContainer() }) { Timeout = TimeSpan.FromSeconds(120) }; // AO3 took 52 s to answer History on 2026-12-03.
// Says what is asking, so AO3 can tell this program apart and block it alone if it ever needs to.
http.DefaultRequestHeaders.UserAgent.ParseAdd("Lanternshelf-spike/0.0 (+https://github.com/hazeliscoding/lanternshelf)");
DateTime? last = null;

try
{
    if (!args.Contains("--signed-out"))
    {
        if (Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Run this in your own terminal: the password is typed, never piped or passed as an argument.");
            return 2;
        }

        Console.Write("AO3 user name or email: ");
        var login = Console.ReadLine() ?? "";
        Console.Write("Password (not shown, not stored): ");
        var password = ReadHidden();

        var form = await Send(HttpMethod.Get, "/users/login");
        var token = Token(form) ?? throw new Stop("The sign-in page had no form token. It may be a challenge page: open requests.log, and don't work around it.");
        var home = await Send(HttpMethod.Post, "/users/login", new()
        {
            ["authenticity_token"] = token,
            ["user[login]"] = login,
            ["user[password]"] = password,
            ["commit"] = "Log in",
        });
        var user = SignedInAs(home) ?? throw new Stop("AO3 didn't sign in. Wrong user name or password, or the form has changed.");
        Console.WriteLine($"Signed in. The session cookie is held in memory only.");

        var history = await Send(HttpMethod.Get, $"/users/{user}/readings");
        var blurbs = Blurbs(history);
        Console.WriteLine($"History page 1: {blurbs.Count} works, {blurbs.Count(b => b.Chapters != "")} with a chapter count, {blurbs.Count(b => b.Updated != "")} with a date.");
        foreach (var group in blurbs.GroupBy(b => b.Visit).OrderByDescending(g => g.Count()))
        {
            Console.WriteLine($"  {group.Count(),3} x  {(group.Key == "" ? "(no visit note)" : group.Key)}");
        }
    }

    var work = await Send(HttpMethod.Get, $"/works/{workId}?view_full_work=true");
    if (work.Contains("This work could have adult content", StringComparison.Ordinal))
    {
        Console.WriteLine("AO3 asked to confirm adult content instead of showing the work. Not confirmed: that is a decision for the roadmap.");
    }

    var file = Path.Combine(folder, $"work-{workId}.html");
    File.WriteAllText(file, work, Encoding.UTF8);
    Console.WriteLine($"Saved {Chapters(work)} chapters, {work.Length / 1024} KB: {file}");
    Console.WriteLine($"Every request is in {log}");
    return 0;
}
catch (Stop stop)
{
    Console.Error.WriteLine(stop.Message);
    Console.Error.WriteLine($"Stopped without retrying. Every request is in {log}");
    return 1;
}

async Task<string> Send(HttpMethod method, string path, Dictionary<string, string>? form = null)
{
    if (last is { } before && DateTime.UtcNow - before < wait)
    {
        var rest = wait - (DateTime.UtcNow - before);
        Console.WriteLine($"Waiting {rest.TotalSeconds:0} s before the next request…");
        await Task.Delay(rest);
    }

    using var request = new HttpRequestMessage(method, Site + path) { Content = form is null ? null : new FormUrlEncodedContent(form) };
    var clock = Stopwatch.StartNew();
    HttpResponseMessage answer;
    string body;
    try
    {
        answer = await http.SendAsync(request);
        body = await answer.Content.ReadAsStringAsync();
    }
    catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
    {
        // No answer is a result too: it goes in the log and stops the run like any refusal.
        var none = string.Create(CultureInfo.InvariantCulture, $"{DateTime.UtcNow:O}  {method,-4} {path.Split('?')[0]}  -> no answer  {clock.ElapsedMilliseconds} ms  {e.GetType().Name}");
        File.AppendAllText(log, none + Environment.NewLine);
        Console.WriteLine(none);
        throw new Stop("AO3 didn't answer in time.");
    }

    using var response = answer;
    last = DateTime.UtcNow;

    // The final address without its query, and never the form: the log holds no credential.
    var landed = response.RequestMessage?.RequestUri?.AbsolutePath ?? path;
    var retry = response.Headers.RetryAfter?.ToString() ?? "-";
    var line = string.Create(CultureInfo.InvariantCulture, $"{last:O}  {method,-4} {path.Split('?')[0]}  -> {(int)response.StatusCode} {landed}  {clock.ElapsedMilliseconds} ms  {body.Length / 1024} KB  retry-after {retry}  server {response.Headers.Server}");
    File.AppendAllText(log, line + Environment.NewLine);
    Console.WriteLine(line);

    return response.IsSuccessStatusCode ? body : throw new Stop($"AO3 answered {(int)response.StatusCode} {response.ReasonPhrase} (retry-after {retry}).");
}

static string ReadHidden()
{
    var typed = new StringBuilder();
    for (var key = Console.ReadKey(intercept: true); key.Key != ConsoleKey.Enter; key = Console.ReadKey(intercept: true))
    {
        if (key.Key == ConsoleKey.Backspace)
        {
            typed.Length = Math.Max(0, typed.Length - 1);
        }
        else if (!char.IsControl(key.KeyChar))
        {
            typed.Append(key.KeyChar);
        }
    }

    Console.WriteLine();
    return typed.ToString();
}

static string? Token(string page) =>
    Regex.Match(page, """<form[^>]*id="new_user"[\s\S]*?name="authenticity_token"[^>]*value="([^"]+)""") is { Success: true } match
        ? WebUtility.HtmlDecode(match.Groups[1].Value)
        : null;

static string? SignedInAs(string page) =>
    Regex.IsMatch(page, """<body[^>]*class="[^"]*\blogged-in\b""") && Regex.Match(page, """id="greeting"[\s\S]*?href="/users/([^"/]+)""") is { Success: true } match
        ? match.Groups[1].Value
        : null;

static List<Blurb> Blurbs(string page)
{
    var starts = Regex.Matches(page, """<li[^>]*id="work_(\d+)""");
    return [.. starts.Select((start, i) =>
    {
        var blurb = page[start.Index..(i + 1 < starts.Count ? starts[i + 1].Index : page.Length)];
        // "Last visited: 02 Dec 2026 (Latest version.) Visited 3 times" becomes "(Latest version.)".
        var visit = Regex.Match(Text(blurb, """<h4[^>]*class="[^"]*\bviewed\b[^"]*"[^>]*>([\s\S]*?)</h4>"""), @"\([^)]*\)").Value;
        return new Blurb(start.Groups[1].Value, Text(blurb, """<dd[^>]*class="chapters"[^>]*>([\s\S]*?)</dd>"""), Text(blurb, """<p[^>]*class="datetime"[^>]*>([\s\S]*?)</p>"""), visit);
    })];
}

static int Chapters(string page) => Regex.Matches(page, """<div[^>]*id="chapter-\d+""").Count;

static string Text(string html, string pattern) =>
    Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(Regex.Match(html, pattern).Groups[1].Value, "<[^>]+>", "")), @"\s+", " ").Trim();

// Invented pages, shaped as AO3's were on 2026-12-02.
static void SelfTest()
{
    const string SignIn = """
        <form class="new_user" id="user_login_small" action="/users/login" method="post"><input type="hidden" name="authenticity_token" value="small" /></form>
        <form class="new_user" id="new_user" action="/users/login" method="post"><input type="hidden" name="authenticity_token" value="a&amp;b==" autocomplete="off" />
        """;
    Check(Token(SignIn) == "a&b==", "the sign-in form's token");
    Check(Token("<html>Just a moment…</html>") is null, "no token on a challenge page");

    Check(SignedInAs("""<body class="logged-in"><ul id="greeting"><li><a href="/users/lamp_keeper">Hi!</a></li>""") == "lamp_keeper", "the signed-in name");
    Check(SignedInAs("""<body class="logged-out"><ul id="greeting"><a href="/users/login">Log In</a>""") is null, "signed out");

    const string History = """
        <li id="work_101" class="reading work blurb group" role="article">
          <p class="datetime">01 Dec 2026</p>
          <dl class="stats"><dd class="chapters"><a href="/works/101/chapters/9">14</a>/?</dd></dl>
          <h4 class="viewed heading"><span>Last visited:</span> 02 Dec 2026 (Update available.) Visited 3 times</h4>
        </li>
        <li id="work_102" class="reading work blurb group" role="article">
          <p class="datetime">20 Nov 2026</p>
          <dl class="stats"><dd class="chapters">9/9</dd></dl>
          <h4 class="viewed heading"><span>Last visited:</span> 21 Nov 2026 (Latest version.) Visited once</h4>
        </li>
        """;
    var blurbs = Blurbs(History);
    Check(blurbs.SequenceEqual([new("101", "14/?", "01 Dec 2026", "(Update available.)"), new("102", "9/9", "20 Nov 2026", "(Latest version.)")]), "the History blurbs");

    Check(Chapters("""<div id="chapters"><div class="chapter" id="chapter-1"></div><div class="chapter" id="chapter-2"></div></div>""") == 2, "the chapters");
}

static void Check(bool ok, string what)
{
    if (!ok)
    {
        throw new InvalidOperationException($"selftest failed: {what}");
    }
}

internal sealed record Blurb(string Work, string Chapters, string Updated, string Visit);

internal sealed class Stop(string message) : Exception(message);
