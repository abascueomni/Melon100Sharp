using Microsoft.Data.Sqlite;

public class Database
{
    private readonly string _connectionString = "Data Source=melon.db";
    internal string ConnectionString => _connectionString;
    public void Initialize()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Songs (
                song_id INTEGER PRIMARY KEY,
                title TEXT NOT NULL,
                artists TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS ChartHistory (
                song_id INTEGER NOT NULL,
                chart_time TEXT NOT NULL,
                rank INTEGER NOT NULL,

                PRIMARY KEY (song_id, chart_time),

                FOREIGN KEY (song_id)
                    REFERENCES Songs(song_id)
            );
            """;

        command.ExecuteNonQuery();
    }

    public int SaveChart(MelonResponse chart)
    {
        var chartData = chart.Response
            ?? throw new InvalidOperationException("Chart response was missing.");

        var chartTime = $"{chartData.RankDay} {chartData.RankHour}";

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();

        var insertedCount = 0;

        foreach (var song in chartData.ChartList)
        {
            var songId = int.Parse(song.SongId!);
            var title = song.SongName!;

            var artists = string.Join(
                ", ",
                song.ArtistList.Select(artist => artist.ArtistName));

            var rank = int.Parse(song.CurrentRank!);

            using var songCommand = connection.CreateCommand();

            songCommand.Transaction = transaction;

            songCommand.CommandText = """
                INSERT INTO Songs (song_id, title, artists)
                VALUES ($song_id, $title, $artists)
                ON CONFLICT(song_id) DO UPDATE SET
                    title = excluded.title,
                    artists = excluded.artists
                """;

            songCommand.Parameters.AddWithValue("$song_id", songId);
            songCommand.Parameters.AddWithValue("$title", title);
            songCommand.Parameters.AddWithValue("$artists", artists);

            songCommand.ExecuteNonQuery();

            using var historyCommand = connection.CreateCommand();

            historyCommand.Transaction = transaction;

            historyCommand.CommandText = """
                INSERT OR IGNORE INTO ChartHistory
                (song_id, chart_time, rank)
                VALUES ($song_id, $chart_time, $rank)
                """;

            historyCommand.Parameters.AddWithValue("$song_id", songId);
            historyCommand.Parameters.AddWithValue("$chart_time", chartTime);
            historyCommand.Parameters.AddWithValue("$rank", rank);

            insertedCount += historyCommand.ExecuteNonQuery();
        }

        transaction.Commit();

        return insertedCount;
    }
}