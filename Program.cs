var client = new MelonClient();
var database = new Database();
var logger = new CollectorLogger();

try
{
    database.Initialize();

    logger.Info("Starting chart collection.");

    var chart = await client.GetChartAsync();

    var chartData = chart.Response
        ?? throw new InvalidOperationException(
            "Chart response was missing.");

    var songs = chartData.ChartList;

    var chartTime = $"{chartData.RankDay} {chartData.RankHour}";

    if (songs.Count != 100)
    {
        logger.Warning(
            $"Expected 100 songs but received {songs.Count}.");
    }

    var insertedCount = database.SaveChart(chart);

    logger.Info(
        $"Collection complete. Chart: {chartTime}. " +
        $"Songs received: {songs.Count}. " +
        $"New records: {insertedCount}");
}
catch (Exception ex)
{
    logger.Error("Chart collection failed.", ex);
    throw;
}