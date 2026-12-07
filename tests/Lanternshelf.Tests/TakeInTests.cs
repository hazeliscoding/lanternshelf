using Lanternshelf.Core;

namespace Lanternshelf.Tests;

// Every page here is an invented work, shaped as AO3's HTML download was on 2026-12-07.
public sealed class TakeInTests : IDisposable
{
    private readonly string _root = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "lanternshelf-" + Guid.NewGuid().ToString("N"))).FullName;
    private readonly string _downloads;
    private readonly Library _library;

    public TakeInTests()
    {
        _downloads = Directory.CreateDirectory(Path.Combine(_root, "Downloads")).FullName;
        _library = new Library(Path.Combine(_root, "Library"));
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private static string Page(int work, string chapters, string words, string text = "The lamp was lit.") => $"""
        <html><head><title>The Lamp Keeper's Tide - saltmarsh_lamp</title><style type="text/css">p.message {"{ text-align: center; }"}</style></head><body>
        <div id="preface">
          <h2 class="toc-heading">Preface</h2>
          <p class="message">
            <b>The Lamp Keeper's Tide</b><br />
            Posted originally on the <a href="https://archiveofourown.org/">Archive of Our Own</a> at <a href="https://archiveofourown.org/works/{work}">https://archiveofourown.org/works/{work}</a>.
          </p>
          <div class="meta">
            <dl class="tags">
              <dt>Rating:</dt>
              <dd><a href="https://archiveofourown.org/tags/General%20Audiences">General Audiences</a></dd>
              <dt>Stats:</dt>
              <dd>
                Published: 2026-11-20
                Words: {words}
                Chapters: {chapters}
              </dd>
            </dl>
            <h1>The Lamp Keeper's Tide</h1>
            <div class="byline">by <a rel="author" href="https://archiveofourown.org/users/saltmarsh_lamp/pseuds/saltmarsh_lamp">saltmarsh_lamp</a></div>
          </div>
        </div>
        <div id="chapters" class="userstuff"><p>{text}</p></div>
        </body></html>
        """;

    private string Downloaded(string content, string name = "The_Lamp_Keepers_Tide.html")
    {
        var file = Path.Combine(_downloads, name);
        File.WriteAllText(file, content);
        return file;
    }

    private string[] Works => [.. Directory.GetFiles(_library.Works).Select(f => Path.GetFileName(f)!)];

    private string[] Versions => Directory.GetFiles(_library.Versions);

    [Fact]
    public void A_download_is_read()
    {
        Assert.Equal(new Download(4242, 14, 61240), Download.Read(Page(4242, "14/?", "61,240")));
        Assert.Null(Download.Read("<html><body>My notes.</body></html>"));
        // Someone's own page that links to a work is not AO3's download.
        Assert.Null(Download.Read("""<html><body><a href="https://archiveofourown.org/works/4242">a fic I liked</a></body></html>"""));
    }

    [Fact]
    public void A_download_is_taken_in_and_reopens()
    {
        var page = Page(4242, "3/3", "9,000");
        var file = Downloaded(page);

        Assert.Equal(Taken.Added, _library.TakeIn(file));

        Assert.Equal(["The_Lamp_Keepers_Tide (4242).html"], Works);
        Assert.Equal(page, File.ReadAllText(Path.Combine(_library.Works, Works[0])));
        Assert.False(File.Exists(file));
        Assert.Empty(Versions);
    }

    [Fact]
    public void A_fuller_download_becomes_the_copy_and_the_old_one_a_version()
    {
        var first = Page(4242, "3/?", "9,000");
        var second = Page(4242, "4/?", "12,500", "The lamp was lit again.");
        _library.TakeIn(Downloaded(first));

        // The browser names a second download of the same title with " (1)".
        Assert.Equal(Taken.Updated, _library.TakeIn(Downloaded(second, "The_Lamp_Keepers_Tide (1).html")));

        Assert.Equal(["The_Lamp_Keepers_Tide (4242).html"], Works);
        Assert.Equal(second, File.ReadAllText(Path.Combine(_library.Works, Works[0])));
        Assert.Equal(first, File.ReadAllText(Assert.Single(Versions)));
    }

    [Theory]
    [InlineData("2/?", "12,500")]
    [InlineData("4/?", "8,000")]
    public void A_shorter_download_is_kept_beside_the_copy_never_over_it(string chapters, string words)
    {
        var full = Page(4242, "3/?", "9,000");
        var less = Page(4242, chapters, words, "Most of it is gone.");
        _library.TakeIn(Downloaded(full));

        Assert.Equal(Taken.KeptAsVersion, _library.TakeIn(Downloaded(less)));

        Assert.Equal(full, File.ReadAllText(Path.Combine(_library.Works, Assert.Single(Works))));
        Assert.Equal(less, File.ReadAllText(Assert.Single(Versions)));
        Assert.Empty(Directory.GetFiles(_downloads));
    }

    [Fact]
    public void The_same_download_twice_changes_nothing()
    {
        var page = Page(4242, "3/3", "9,000");
        _library.TakeIn(Downloaded(page));

        Assert.Equal(Taken.AlreadyHere, _library.TakeIn(Downloaded(page)));

        Assert.Single(Works);
        Assert.Empty(Versions);
        Assert.Empty(Directory.GetFiles(_downloads));
    }

    [Fact]
    public void A_file_that_is_not_an_AO3_download_is_left_alone()
    {
        var file = Downloaded("<html><body>Bank statement</body></html>", "statement.html");

        Assert.Equal(Taken.NotADownload, _library.TakeIn(file));

        Assert.Equal("<html><body>Bank statement</body></html>", File.ReadAllText(file));
        Assert.Empty(Works);
    }

    [Fact]
    public void A_write_that_fails_leaves_the_old_copy_whole_and_the_download_in_place()
    {
        var full = Page(4242, "3/?", "9,000");
        _library.TakeIn(Downloaded(full));
        var copy = Path.Combine(_library.Works, Works[0]);
        // Something in the way of the temporary file makes the write fail halfway.
        Directory.CreateDirectory(copy + ".tmp");
        var file = Downloaded(Page(4242, "4/?", "12,500"));

        Assert.ThrowsAny<Exception>(() => _library.TakeIn(file));

        Assert.Equal(full, File.ReadAllText(copy));
        Assert.True(File.Exists(file));
    }

    [Fact]
    public void A_download_saved_straight_into_Works_gets_its_number()
    {
        var file = Path.Combine(_library.Works, "The_Lamp_Keepers_Tide.html");
        File.WriteAllText(file, Page(4242, "3/3", "9,000"));

        Assert.Equal(Taken.Added, _library.TakeIn(file));
        Assert.Equal(["The_Lamp_Keepers_Tide (4242).html"], Works);
        Assert.Equal(Taken.AlreadyHere, _library.TakeIn(Path.Combine(_library.Works, Works[0])));
        Assert.Single(Works);
    }

    [Fact]
    public async Task A_download_arriving_in_the_watched_folder_is_taken_in()
    {
        Downloaded("<html><body>Bank statement</body></html>", "statement.html");
        using var intake = new Intake(_library, _downloads);
        // As a browser does: written under another name, renamed when complete.
        var partial = Path.Combine(_downloads, "The_Lamp_Keepers_Tide.html.crdownload");
        File.WriteAllText(partial, Page(4242, "3/3", "9,000"));
        File.Move(partial, Path.Combine(_downloads, "The_Lamp_Keepers_Tide.html"));

        for (var i = 0; i < 100 && Works.Length == 0; i++)
        {
            await Task.Delay(100, TestContext.Current.CancellationToken);
        }

        Assert.Equal(["The_Lamp_Keepers_Tide (4242).html"], Works);
        Assert.Equal(["statement.html"], Directory.GetFiles(_downloads).Select(Path.GetFileName));
    }
}
