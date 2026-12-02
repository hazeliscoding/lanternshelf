using System.Globalization;

namespace Lanternshelf.Core;

/// <summary>The short texts a work's row shows, worded as AO3 and the mockup word them.</summary>
public static class Labels
{
    public static string Chapters(Work work) =>
        $"{work.Chapters}/{work.TotalChapters?.ToString(CultureInfo.InvariantCulture) ?? "?"} chapters";

    public static string Status(Work work) => work.Complete ? "Complete" : "Work in progress";

    public static string Words(Work work) => $"{work.Words.ToString("N0", CultureInfo.InvariantCulture)} words";

    public static string Read(TimeSpan since) => since switch
    {
        { TotalMinutes: < 1 } => "Read just now",
        { TotalHours: < 1 } => $"Read {(int)since.TotalMinutes}m ago",
        { TotalDays: < 1 } => $"Read {(int)since.TotalHours}h ago",
        _ => $"Read {(int)since.TotalDays}d ago",
    };
}
