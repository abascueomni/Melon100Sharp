Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

var database = new Database();

var askMode = args.Any(
    arg => arg.Equals("--ask", StringComparison.OrdinalIgnoreCase));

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

var client = new MelonClient();
var logger = new CollectorLogger();

var collector = new Collector(client, database, logger);

await collector.RunAsync();