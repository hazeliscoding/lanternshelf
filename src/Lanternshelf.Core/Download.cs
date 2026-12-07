using System.Globalization;
using System.Text.RegularExpressions;

namespace Lanternshelf.Core;

/// <summary>What Lanternshelf needs to know about one of AO3's HTML downloads to file it.</summary>
public sealed record Download(int WorkId, int Chapters, int Words)
{
    /// <summary>Null when the page isn't an AO3 download, so the file is left alone.</summary>
    public static Download? Read(string html)
    {
        // The preface and its tags open the file. Only that part is searched, so a huge or crafted page costs no more than a real one.
        var top = html[..Math.Min(html.Length, 200_000)];
        // AO3's own preface line, not just any link to a work: a page that merely mentions a fic is someone else's file.
        var work = Regex.Match(top, """<div id="preface">[\s\S]{0,2000}?Posted originally on the\s+<a href="https?://archiveofourown\.org/?">Archive of Our Own</a>\s+at\s+<a href="https?://archiveofourown\.org/works/(\d+)["/]""");
        if (!work.Success || !int.TryParse(work.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var id))
        {
            return null;
        }

        var stats = Regex.Match(top[work.Index..], """<dt>Stats:</dt>\s*<dd>([\s\S]{0,2000}?)</dd>""").Groups[1].Value;
        return new(id, Number(stats, "Chapters"), Number(stats, "Words"));
    }

    // "Words: 61,240" and "Chapters: 14/?" give 61240 and 14. A missing figure counts as 0, so it never looks fuller.
    private static int Number(string stats, string label) =>
        int.TryParse(Regex.Match(stats, label + @":\s*([\d,]+)").Groups[1].Value.Replace(",", "", StringComparison.Ordinal), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : 0;
}
