public class Collector
{
    private readonly MelonClient _client;
    private readonly Database _database;
    private readonly CollectorLogger _logger;

    public Collector(
        MelonClient client,
        Database database,
        CollectorLogger logger)
    {
        _client = client;
        _database = database;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        try
        {
            _database.Initialize();

            _logger.Info("Starting chart collection.");

            var chart = await _client.GetChartAsync();

            var chartData = chart.Response
                ?? throw new InvalidOperationException(
                    "Chart response was missing.");

            var songs = chartData.ChartList;

            var chartTime = $"{chartData.RankDay} {chartData.RankHour}";

            if (songs.Count != 100)
            {
                _logger.Warning(
                    $"Expected 100 songs but received {songs.Count}.");
            }

            var insertedCount = _database.SaveChart(chart);

            _logger.Info(
                $"Collection complete. Chart: {chartTime}. " +
                $"Songs received: {songs.Count}. " +
                $"New records: {insertedCount}");
        }
        catch (Exception ex)
        {
            _logger.Error("Chart collection failed.", ex);
            throw;
        }
    }
}