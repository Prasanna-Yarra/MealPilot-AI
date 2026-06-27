using System.Text.Json.Serialization;

namespace MealPilot.Api.Models.Dify;

public class DifyChatRequest
{
    [JsonPropertyName("inputs")]
    public DifyChatInputs Inputs { get; set; } = new();

    [JsonPropertyName("query")]
    public string Query { get; set; } = string.Empty;

    [JsonPropertyName("response_mode")]
    public string ResponseMode { get; set; } = "streaming";

    [JsonPropertyName("user")]
    public string User { get; set; } = string.Empty;
}
