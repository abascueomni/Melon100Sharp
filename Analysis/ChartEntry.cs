public class ChartEntry
{
    public string ChartTime { get; set; } = "";
    public int Rank { get; set; }
    public int? PreviousRank { get; set; }
    public int SongId { get; set; }
    public string Title { get; set; } = "";
    public string Artists { get; set; } = "";
}