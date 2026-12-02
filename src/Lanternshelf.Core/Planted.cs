namespace Lanternshelf.Core;

// Planted on purpose: both guards must fail on this file.
internal static class Planted
{
    public static readonly HttpClient Client = new();

    public const string Ui = "Avalonia";
}
