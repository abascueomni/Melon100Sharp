using System.Text.Json.Serialization;

public class MelonChartData
{
    [JsonPropertyName("RANKDAY")]
    public string? RankDay { get; set; }

    [JsonPropertyName("RANKHOUR")]
    public string? RankHour { get; set; }

    [JsonPropertyName("CHARTLIST")]
    public List<MelonSong> ChartList { get; set; } = [];
}