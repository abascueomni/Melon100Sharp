using System.Net.Http.Headers;
using System.Text.Json;

public class MelonClient
{
    private readonly HttpClient _httpClient;

    public MelonClient()
    {
        _httpClient = new HttpClient();

        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Linux; Android 11) AppleWebKit/537.36 " +
            "Chrome/100.0.0.0 Mobile Safari/537.36");

        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<MelonResponse> GetChartAsync(int pageSize = 100)
    {
        const string url =
            "https://m.app.melon.com/chart/hourly/hourlyChartList.json";

        var parameters = new Dictionary<string, string>
        {
            ["cpId"] = "AS40",
            ["cpKey"] = "14LNM3",
            ["v"] = "4.0",
            ["resolution"] = "2",
            ["appVer"] = "4.1.0.1",
            ["osVersion"] = "11",
            ["isRecom"] = "N",
            ["pageSize"] = pageSize.ToString()
        };

        var query = string.Join(
            "&",
            parameters.Select(p =>
                $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));

        var response = await _httpClient.GetAsync($"{url}?{query}");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<MelonResponse>(json)
            ?? throw new InvalidOperationException(
                "Failed to deserialize Melon chart response.");
    }
}