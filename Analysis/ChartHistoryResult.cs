public class ChartHistoryResult
{
    public string StartDate { get; set; } = "";
    public string EndDate { get; set; } = "";
    public List<ChartEntry> Results { get; set; } = [];
}