using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Lanternshelf.Core;
using Lanternshelf.Desktop;
using Lanternshelf.Desktop.Views;

namespace Lanternshelf.Tests;

public class LibraryTests
{
    private static Task OnWindow(Action<MainWindow, List<string>> test) => Ui.Session.Dispatch(() =>
    {
        var window = new MainWindow();
        window.Show();
        Dispatcher.UIThread.RunJobs();
        try
        {
            test(window, [.. window.GetVisualDescendants().OfType<TextBlock>().Select(block => block.Text ?? "")]);
        }
        finally
        {
            window.Quit();
        }
    }, TestContext.Current.CancellationToken);

    [Fact]
    public Task The_library_lists_every_invented_work() => OnWindow((_, text) =>
    {
        Assert.Contains("Your Library", text);
        Assert.Contains("6 works safely archived", text);
        Assert.All(SampleLibrary.Works, work => Assert.Contains(work.Title, text));
        Assert.Contains("by saltmarsh_lamp", text);
        Assert.Contains("14/? chapters   Work in progress   61,240 words", text);
        Assert.Contains("Read 2h ago", text);
    });

    // Avalonia falls back to the system font without a word when an embedded one fails to load.
    [Fact]
    public Task Titles_use_the_bundled_Literata() => OnWindow((window, _) =>
    {
        var title = window.GetVisualDescendants().OfType<TextBlock>().Single(block => block.Text == "Your Library");
        var typeface = new Typeface(title.FontFamily, title.FontStyle, title.FontWeight);
        Assert.True(FontManager.Current.TryGetGlyphTypeface(typeface, out var glyphs));
        Assert.Equal("Literata", glyphs.FamilyName);
        Assert.Equal(FontWeight.Bold, glyphs.Weight);
    });

    [Fact]
    public Task Closing_the_window_hides_it_and_the_tray_brings_it_back() => Ui.Session.Dispatch(() =>
    {
        var window = new MainWindow();
        var closed = false;
        window.Closed += (_, _) => closed = true;
        window.Show();

        window.Close();
        Assert.False(window.IsVisible);
        Assert.False(closed);

        window.Toggle();
        Assert.True(window.IsVisible);
        window.Toggle();
        Assert.False(window.IsVisible);

        window.Quit();
        Assert.True(closed);
    }, TestContext.Current.CancellationToken);

    // On Windows, Avalonia draws the tray menu with these controls. Without a theme they have no
    // template, so the menu opens empty and Quit can't be clicked.
    [Fact]
    public Task The_tray_has_an_icon_a_menu_and_templates_to_draw_it() => Ui.Session.Dispatch(() =>
    {
        var app = Application.Current!;
        var tray = Assert.Single(TrayIcon.GetIcons(app)!);
        Assert.NotNull(tray.Icon);
        Assert.Equal(["Open Lanternshelf", "-", "Quit"], tray.Menu!.Items.OfType<NativeMenuItem>().Select(item => item.Header));

        Assert.True(app.TryGetResource(typeof(MenuFlyoutPresenter), ThemeVariant.Default, out var presenter));
        Assert.IsType<ControlTheme>(presenter);
        Assert.True(app.TryGetResource(typeof(MenuItem), ThemeVariant.Default, out var item));
        Assert.IsType<ControlTheme>(item);
    }, TestContext.Current.CancellationToken);

    [Theory]
    [InlineData(0, "Read just now")]
    [InlineData(59, "Read 59m ago")]
    [InlineData(60, "Read 1h ago")]
    [InlineData(60 * 24, "Read 1d ago")]
    public void Read_labels_count_in_minutes_hours_then_days(int minutes, string label) =>
        Assert.Equal(label, Labels.Read(TimeSpan.FromMinutes(minutes)));

    [Fact]
    public void A_work_is_complete_when_every_chapter_is_out()
    {
        var work = SampleLibrary.Works[2];
        Assert.True(work.Complete);
        Assert.Equal("9/9 chapters", Labels.Chapters(work));
        Assert.Equal("Complete", Labels.Status(work));
        Assert.False((work with { TotalChapters = null }).Complete);
    }
}
