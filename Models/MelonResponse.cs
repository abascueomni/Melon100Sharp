using System.Text.Json.Serialization;

public class MelonResponse
{
    [JsonPropertyName("response")]
    public MelonChartData? Response { get; set; }
}