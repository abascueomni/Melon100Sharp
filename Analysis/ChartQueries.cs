using Microsoft.Data.Sqlite;

public class ChartQueries
{
    private readonly string _connectionString;

    public ChartQueries(Database database)
    {
        _connectionString = database.ConnectionString;
    }

    public CollectionInfo GetCollectionInfo()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT
                (SELECT COUNT(*) FROM Songs),
                (SELECT COUNT(*) FROM ChartHistory),
                COUNT(DISTINCT chart_time),
                MIN(chart_time),
                MAX(chart_time)
            FROM ChartHistory
            """;

        using var reader = command.ExecuteReader();
        reader.Read();

        return new CollectionInfo
        {
            UniqueSongs = reader.GetInt32(0),
            HistoricalRankings = reader.GetInt32(1),
            ChartSnapshots = reader.GetInt32(2),
            FirstChart = reader.IsDBNull(3) ? null : reader.GetString(3),
            LastChart = reader.IsDBNull(4) ? null : reader.GetString(4)
        };
    }

    public List<ChartEntry> GetChartEntries(
        string startDate,
        string endDate,
        int rankThreshold)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            WITH chart_times AS (
                SELECT
                    chart_time,
                    LAG(chart_time) OVER (ORDER BY chart_time)
                        AS previous_chart_time
                FROM (
                    SELECT DISTINCT chart_time
                    FROM ChartHistory
                )
            ),
            rank_changes AS (
                SELECT
                    ch.chart_time,
                    ch.rank,
                    ch.song_id,
                    s.title,
                    s.artists,
                    previous.rank AS previous_rank,
                    ct.previous_chart_time
                FROM ChartHistory ch
                JOIN Songs s ON ch.song_id = s.song_id
                JOIN chart_times ct ON ch.chart_time = ct.chart_time
                LEFT JOIN ChartHistory previous
                    ON previous.song_id = ch.song_id
                    AND previous.chart_time = ct.previous_chart_time
            )
            SELECT
                chart_time,
                rank,
                previous_rank,
                song_id,
                title,
                artists
            FROM rank_changes
            WHERE chart_time BETWEEN $start_date AND $end_date
              AND previous_chart_time IS NOT NULL
              AND rank <= $rank_threshold
              AND (previous_rank IS NULL OR previous_rank > $rank_threshold)
            ORDER BY chart_time, rank
            """;

        command.Parameters.AddWithValue("$start_date", startDate);
        command.Parameters.AddWithValue("$end_date", endDate);
        command.Parameters.AddWithValue("$rank_threshold", rankThreshold);

        var results = new List<ChartEntry>();

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            results.Add(new ChartEntry
            {
                ChartTime = reader.GetString(0),
                Rank = reader.GetInt32(1),
                PreviousRank = reader.IsDBNull(2)
                    ? null
                    : reader.GetInt32(2),
                SongId = reader.GetInt32(3),
                Title = reader.GetString(4),
                Artists = reader.GetString(5)
            });
        }

        return results;
    }

    public ChartHistoryResult GetChartHistory(
        string startDate,
        string endDate)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT
                h.chart_time,
                h.rank,
                s.song_id,
                s.title,
                s.artists
            FROM ChartHistory h
            JOIN Songs s ON h.song_id = s.song_id
            WHERE h.chart_time BETWEEN $start_date AND $end_date
            ORDER BY h.chart_time, h.rank
            """;

        command.Parameters.AddWithValue("$start_date", startDate);
        command.Parameters.AddWithValue("$end_date", endDate);

        var results = new List<ChartEntry>();

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            results.Add(new ChartEntry
            {
                ChartTime = reader.GetString(0),
                Rank = reader.GetInt32(1),
                SongId = reader.GetInt32(2),
                Title = reader.GetString(3),
                Artists = reader.GetString(4)
            });
        }

        return new ChartHistoryResult
        {
            StartDate = startDate,
            EndDate = endDate,
            Results = results
        };
    }
    public ArtistPerformance GetArtistPerformance(
        string artist,
        string startDate,
        string endDate)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT
                s.song_id,
                s.title,
                COUNT(*) AS chart_appearances,
                MIN(h.rank) AS peak_rank,
                SUM(CASE WHEN h.rank <= 5 THEN 1 ELSE 0 END)
                    AS top_5_appearances,
                SUM(CASE WHEN h.rank <= 10 THEN 1 ELSE 0 END)
                    AS top_10_appearances
            FROM ChartHistory h
            JOIN Songs s ON h.song_id = s.song_id
            WHERE h.chart_time BETWEEN $start_date AND $end_date
            AND lower(s.artists) LIKE '%' || lower($artist) || '%'
            GROUP BY s.song_id, s.title
            ORDER BY peak_rank, s.title
            """;

        command.Parameters.AddWithValue("$artist", artist);
        command.Parameters.AddWithValue("$start_date", startDate);
        command.Parameters.AddWithValue("$end_date", endDate);

        var result = new ArtistPerformance
        {
            Artist = artist,
            StartDate = startDate,
            EndDate = endDate
        };

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var song = new ArtistSongPerformance
            {
                SongId = reader.GetInt32(0),
                Title = reader.GetString(1),
                ChartAppearances = reader.GetInt32(2),
                PeakRank = reader.GetInt32(3),
                Top5Appearances = reader.GetInt32(4),
                Top10Appearances = reader.GetInt32(5)
            };

            result.Songs.Add(song);

            result.ChartAppearances += song.ChartAppearances;
            result.Top5Appearances += song.Top5Appearances;
            result.Top10Appearances += song.Top10Appearances;

            if (result.PeakRank is null ||
                song.PeakRank < result.PeakRank)
            {
                result.PeakRank = song.PeakRank;
            }
        }

        result.DistinctSongs = result.Songs.Count;

        return result;
    }
}