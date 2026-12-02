using Lanternshelf.Core;

namespace Lanternshelf.Desktop;

/// <summary>Invented works for the placeholder screen. None is a real fic. M2 and M3 replace this with the library folder.</summary>
public static class SampleLibrary
{
    public static IReadOnlyList<Work> Works { get; } =
    [
        new("What the Aetheryte Remembers", "saltmarsh_lamp", "Final Fantasy XIV", "G'raha Tia/Warrior of Light",
            ["Slow Burn", "Post-Endwalker", "Found Family", "Letters"],
            "The Scions scatter, as they always do. One of them keeps writing anyway, and the letters start arriving in places no courier has ever been.",
            14, null, 61240, 62, TimeSpan.FromHours(2)),
        new("The Quiet Between Bells", "vesperine", "Original Work", "Original Male Character/Original Male Character",
            ["Slow Burn", "Night Watch", "Lighthouse"],
            "Two keepers, one light, and a winter rota that never quite lets them share a shift. They leave each other notes in the logbook instead.",
            12, 15, 54800, 75, TimeSpan.FromHours(5)),
        new("A Ledger of Small Mercies", "threadbare_ink", "Original Work", "Original Female Character & Original Female Character",
            ["Epistolary", "Bookshop", "Hurt/Comfort"],
            "The shop's accounts never balance, because someone keeps writing off the debts of people who can't pay. The new clerk decides to find out who.",
            9, 9, 38110, 100, TimeSpan.FromDays(1)),
        new("Tidewater Hours", "kelp_and_candle", "Original Work", "Original Character/Original Character",
            ["Seaside", "Fluff", "Tea"],
            "A ferry that runs twice a day, a tea room that opens when it feels like it, and two people who keep missing each other by one sailing.",
            6, 20, 21450, 30, TimeSpan.FromDays(3)),
        new("Marginalia", "oddment", "Original Work", "Original Nonbinary Character/Original Female Character",
            ["Library", "Annotations", "Enemies to Friends"],
            "Somebody is arguing with her in pencil, in the margins of every book she returns. She starts borrowing books just to answer.",
            22, 22, 97300, 12, TimeSpan.FromDays(6)),
        new("Seven Lamps on the North Road", "emberwick", "Original Work", "Gen",
            ["Road Trip", "Found Family", "Winter"],
            "A lamplighter's apprentice inherits a route nobody has walked in years, a cart, and a list of seven lamps that must not go out.",
            3, null, 9870, 0, TimeSpan.FromDays(9)),
    ];
}
