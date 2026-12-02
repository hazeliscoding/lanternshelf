using Lanternshelf.Core;

namespace Lanternshelf.Desktop.Views;

/// <summary>A work as one row of the library shows it.</summary>
public sealed class WorkRow(Work work)
{
    public Work Work { get; } = work;

    public string Initial => Work.Title[..1];

    public string Byline => $"by {Work.Author}";

    public string Details => $"{Labels.Chapters(Work)}   {Labels.Status(Work)}   {Labels.Words(Work)}";

    public string Read => Labels.Read(Work.SinceRead);

    public string Percent => $"{Work.PercentRead}%";
}
