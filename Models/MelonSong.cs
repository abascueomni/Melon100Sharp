using System.Text.Json.Serialization;

public class MelonSong
{
    [JsonPropertyName("SONGID")]
    public string? SongId { get; set; }

    [JsonPropertyName("SONGNAME")]
    public string? SongName { get; set; }

    [JsonPropertyName("CURRANK")]
    public string? CurrentRank { get; set; }

    [JsonPropertyName("ARTISTLIST")]
    public List<MelonArtist> ArtistList { get; set; } = [];
}