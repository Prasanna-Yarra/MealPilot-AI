using System.Text.Json.Serialization;

namespace MealPilot.Api.Models.Dify;

public class DifyStreamEvent
{
    [JsonPropertyName("event")]
    public string? Event { get; set; }

    [JsonPropertyName("answer")]
    public string? Answer { get; set; }

    [JsonPropertyName("data")]
    public DifyStreamEventData? Data { get; set; }

    public bool IsMessageEvent =>
        string.Equals(Event, "message", StringComparison.OrdinalIgnoreCase);

    public string? GetOutputText() =>
        Data?.Outputs?.Answer ?? Data?.Outputs?.Text;
}

public class DifyStreamEventData
{
    [JsonPropertyName("outputs")]
    public DifyStreamEventOutputs? Outputs { get; set; }
}

public class DifyStreamEventOutputs
{
    [JsonPropertyName("answer")]
    public string? Answer { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }
}
