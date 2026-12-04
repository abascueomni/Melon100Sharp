public class ArtistPerformance
{
    public string Artist { get; set; } = "";
    public string StartDate { get; set; } = "";
    public string EndDate { get; set; } = "";

    public int DistinctSongs { get; set; }
    public int? PeakRank { get; set; }

    public int ChartAppearances { get; set; }
    public int Top5Appearances { get; set; }
    public int Top10Appearances { get; set; }

    public List<ArtistSongPerformance> Songs { get; set; } = [];
}

public class ArtistSongPerformance
{
    public int SongId { get; set; }
    public string Title { get; set; } = "";
    public int PeakRank { get; set; }

    public int ChartAppearances { get; set; }
    public int Top5Appearances { get; set; }
    public int Top10Appearances { get; set; }
}