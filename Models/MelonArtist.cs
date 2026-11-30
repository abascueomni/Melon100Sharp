using System.Text.Json.Serialization;

public class MelonArtist
{
    [JsonPropertyName("ARTISTNAME")]
    public string? ArtistName { get; set; }
}