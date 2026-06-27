namespace MealPilot.Api.Configuration;

public class CommerceSettings
{
    public const string SectionName = "Commerce";

    /// <summary>
    /// Master switch for Swiggy MCP commerce integrations (future phase).
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Swiggy MCP server base URL (future phase).
    /// </summary>
    public string McpBaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Swiggy MCP API key. Prefer environment variable Commerce__ApiKey in production.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;
}
