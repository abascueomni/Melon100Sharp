using Microsoft.Data.Sqlite;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

var database = new Database();

var askMode = args.Any(
    arg => arg.Equals("--ask", StringComparison.OrdinalIgnoreCase));
var debugMode = args.Any(
    arg => arg.Equals("--debug", StringComparison.OrdinalIgnoreCase));

if (askMode)
{
    var queries = new ChartQueries(database);
    var analyst = new MelonAnalyst(queries);

    Console.Write("Ask about Melon charts: ");
    var question = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(question))
    {
        Console.WriteLine("No question provided.");
        return;
    }

    var answer = await analyst.AskAsync(question);

    Console.WriteLine("\n" + answer);

    return;
}
if (debugMode)
{
    var queries = new ChartQueries(database);
    var report = queries.GetArtistPerformance(
        "RESCENE",
        "2026.11.15 00:00",
        "2026.11.15 23:59"
    );

    Console.WriteLine($"Artist: {report.Artist}");
    Console.WriteLine($"Distinct songs: {report.DistinctSongs}");
    Console.WriteLine($"Peak rank: {report.PeakRank}");
    Console.WriteLine($"Total appearances: {report.ChartAppearances}");
    Console.WriteLine($"Top 5 appearances: {report.Top5Appearances}");
    Console.WriteLine($"Top 10 appearances: {report.Top10Appearances}");

    Console.WriteLine("\nSong breakdown:");

    foreach (var song in report.Songs)
    {
        Console.WriteLine(
            $"{song.Title} | Peak: #{song.PeakRank} | " +
            $"Appearances: {song.ChartAppearances} | " +
            $"Top 5: {song.Top5Appearances} | " +
            $"Top 10: {song.Top10Appearances}"
        );
    }

    return;
}


var client = new MelonClient();
var logger = new CollectorLogger();

var collector = new Collector(client, database, logger);

await collector.RunAsync();