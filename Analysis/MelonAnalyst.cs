
using OpenAI.Responses;
using System.Text.Json;

#pragma warning disable OPENAI001

public class MelonAnalyst
{
    private readonly ResponsesClient _client;
    private readonly ChartQueries _queries;

    private const string Model = "gpt-5.4-mini";

    private static readonly FunctionTool CollectionInfoTool =
        ResponseTool.CreateFunctionTool(
            functionName: "get_collection_info",
            functionDescription:
                "Get statistics about the locally collected Melon chart history, including unique songs, historical rankings, number of snapshots, and date range.",
            functionParameters: BinaryData.FromBytes("""
            {
                "type": "object",
                "properties": {},
                "required": []
            }
            """u8.ToArray()),
            strictModeEnabled: false
        );
    private static readonly FunctionTool ChartEntriesTool =
        ResponseTool.CreateFunctionTool(
        functionName: "get_chart_entries",
        functionDescription:
            "Find songs that entered a specified chart ranking threshold during a date range. " +
            "Dates must use the format yyyy.MM.dd HH:mm. " +
            "A song is included when it reaches the threshold after being outside it, " +
            "or when it appears in the chart for the first time. " +
            "Entries are determined by comparing consecutive collected chart snapshots, " +
            "not by the song's original release date or its first-ever Melon chart appearance. " +
            "The results include the snapshot time, rank, previous rank, song title, and artists.",
        functionParameters: BinaryData.FromBytes("""
        {
            "type": "object",
            "properties": {
                "start_date": {
                    "type": "string",
                    "description": "Beginning of the date range, format yyyy.MM.dd HH:mm"
                },
                "end_date": {
                    "type": "string",
                    "description": "End of the date range, format yyyy.MM.dd HH:mm"
                },
                "rank_threshold": {
                    "type": "integer",
                    "description": "Maximum chart rank to include, such as 10 for Top 10"
                }
            },
            "required": ["start_date", "end_date", "rank_threshold"]
        }
        """u8.ToArray()),
        strictModeEnabled: false
    );
    private static readonly FunctionTool ChartHistoryTool =
    ResponseTool.CreateFunctionTool(
        functionName: "get_chart_history",
        functionDescription:
            "Retrieve all collected Melon chart rankings within a date range. " +
            "Dates must use the format yyyy.MM.dd HH:mm. " +
            "Returns chart time, rank, song ID, title, and artists for every ranking. " +
            "Use a focused date range when possible because this can return many records. " +
            "This tool provides historical snapshots, not just songs entering a ranking threshold.",
        functionParameters: BinaryData.FromBytes("""
        {
            "type": "object",
            "properties": {
                "start_date": {
                    "type": "string",
                    "description": "Beginning of the date range, format yyyy.MM.dd HH:mm"
                },
                "end_date": {
                    "type": "string",
                    "description": "End of the date range, format yyyy.MM.dd HH:mm"
                }
            },
            "required": ["start_date", "end_date"]
        }
        """u8.ToArray()),
        strictModeEnabled: false
    );
    private static readonly FunctionTool ArtistPerformanceTool =
    ResponseTool.CreateFunctionTool(
        functionName: "get_artist_performance",
        functionDescription:
            "Analyze an artist's performance on the Melon chart over a date range. " +
            "Dates must use the format yyyy.MM.dd HH:mm. " +
            "If the user omits the year, assume the most relevant year in the collected chart data, " +
            "not an arbitrary historical year. Use get_collection_info if needed " +
            "to determine the collection's date range. " +
            "Returns distinct songs, best peak rank, total chart appearances, " +
            "Top 5 appearances, Top 10 appearances, and a breakdown for each song. " +
            "Appearances count individual song placements in collected chart snapshots, " +
            "not continuous time or unique snapshots. " +
            "Artist matching is case-insensitive and supports partial artist names, " +
            "including names with Korean aliases.",
        functionParameters: BinaryData.FromBytes("""
        {
            "type": "object",
            "properties": {
                "artist": {
                    "type": "string",
                    "description": "Artist name to search for, such as RESCENE"
                },
                "start_date": {
                    "type": "string",
                    "description": "Beginning of the date range, format yyyy.MM.dd HH:mm"
                },
                "end_date": {
                    "type": "string",
                    "description": "End of the date range, format yyyy.MM.dd HH:mm"
                }
            },
            "required": ["artist", "start_date", "end_date"]
        }
        """u8.ToArray()),
        strictModeEnabled: false
    );
    public MelonAnalyst(ChartQueries queries)
    {
        _queries = queries;

        var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
            ?? throw new InvalidOperationException(
                "OPENAI_API_KEY environment variable is missing.");

        _client = new ResponsesClient(apiKey);
    }

    public async Task<string> AskAsync(string question)
    {
        List<ResponseItem> inputItems =
        [
            ResponseItem.CreateUserMessageItem(question)
        ];

        bool requiresAction;

        do
        {
            requiresAction = false;

            var options = new CreateResponseOptions(Model, inputItems)
            {
                Tools = { CollectionInfoTool, ChartEntriesTool, ChartHistoryTool, ArtistPerformanceTool }
            };

            var result = await _client.CreateResponseAsync(options);
            var response = result.Value;

            inputItems.AddRange(response.OutputItems);

            foreach (var outputItem in response.OutputItems)
            {
                if (outputItem is FunctionCallResponseItem functionCall)
                {
                    string functionOutput;

                    switch (functionCall.FunctionName)
                    {
                        case "get_collection_info":
                        {
                            var info = _queries.GetCollectionInfo();
                            functionOutput = JsonSerializer.Serialize(info);
                            break;
                        }
                        case "get_chart_entries":
                        {
                            using var arguments = JsonDocument.Parse(
                                functionCall.FunctionArguments);

                            var root = arguments.RootElement;

                            string startDate = root.GetProperty("start_date").GetString()
                                ?? throw new ArgumentException("Missing start_date.");

                            string endDate = root.GetProperty("end_date").GetString()
                                ?? throw new ArgumentException("Missing end_date.");

                            int rankThreshold = root.GetProperty("rank_threshold").GetInt32();

                            var entries = _queries.GetChartEntries(
                                startDate,
                                endDate,
                                rankThreshold);

                            functionOutput = JsonSerializer.Serialize(entries);
                            break;
                        }
                        case "get_chart_history":
                        {
                            using var arguments = JsonDocument.Parse(
                                functionCall.FunctionArguments);

                            var root = arguments.RootElement;

                            string startDate = root.GetProperty("start_date").GetString()
                                ?? throw new ArgumentException("Missing start_date.");

                            string endDate = root.GetProperty("end_date").GetString()
                                ?? throw new ArgumentException("Missing end_date.");

                            var history = _queries.GetChartHistory(startDate, endDate);

                            functionOutput = JsonSerializer.Serialize(history);
                            break;
                        }
                        case "get_artist_performance":
                        {
                            using var arguments = JsonDocument.Parse(
                                functionCall.FunctionArguments);

                            var root = arguments.RootElement;

                            string artist = root.GetProperty("artist").GetString()
                                ?? throw new ArgumentException("Missing artist.");

                            string startDate = root.GetProperty("start_date").GetString()
                                ?? throw new ArgumentException("Missing start_date.");

                            string endDate = root.GetProperty("end_date").GetString()
                                ?? throw new ArgumentException("Missing end_date.");

                            var performance = _queries.GetArtistPerformance(
                                artist,
                                startDate,
                                endDate);

                            functionOutput = JsonSerializer.Serialize(performance);
                            break;
                        }
                        default:
                            throw new NotImplementedException(
                                $"Unknown function: {functionCall.FunctionName}");
                    }

                    inputItems.Add(
                        new FunctionCallOutputResponseItem(
                            functionCall.CallId,
                            functionOutput
                        )
                    );

                    requiresAction = true;
                }
            }

            if (!requiresAction)
            {
                return response.GetOutputText();
            }

        } while (requiresAction);

        return "No response received.";
    }
}

#pragma warning restore OPENAI001
