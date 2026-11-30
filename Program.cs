var askMode = args.Any(
    arg => arg.Equals("--ask", StringComparison.OrdinalIgnoreCase));

if (askMode)
{
    Console.WriteLine("AI analysis is not implemented yet.");
    return;
}

var client = new MelonClient();
var database = new Database();
var logger = new CollectorLogger();

var collector = new Collector(client, database, logger);

await collector.RunAsync();