namespace Lanternshelf.Core;

/// <summary>One fic on AO3, whole. <paramref name="TotalChapters"/> is null while the author hasn't said how many there will be.</summary>
public sealed record Work(
    string Title,
    string Author,
    string Fandom,
    string Relationship,
    IReadOnlyList<string> Tags,
    string Summary,
    int Chapters,
    int? TotalChapters,
    int Words,
    int PercentRead,
    TimeSpan SinceRead)
{
    public bool Complete => TotalChapters == Chapters;
}
