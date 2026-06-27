namespace MealPilot.Api.Configuration;

public class DifySettings
{
    public const string SectionName = "Dify";

    /// <summary>
    /// Full Dify chat-messages endpoint URL.
    /// </summary>
    public string ChatMessagesUrl { get; set; } = string.Empty;

    /// <summary>
    /// Dify app API key. Prefer environment variable Dify__ApiKey in production.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// End-user identifier sent to Dify on each request.
    /// </summary>
    public string UserId { get; set; } = string.Empty;
}
