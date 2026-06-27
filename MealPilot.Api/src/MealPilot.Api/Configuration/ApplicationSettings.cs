namespace MealPilot.Api.Configuration;

public class ApplicationSettings
{
    public const string SectionName = "Application";

    public string ApplicationName { get; set; } = "MealPilot API";

    /// <summary>
    /// Default timeout for outbound HTTP calls to external providers.
    /// </summary>
    public int ExternalRequestTimeoutSeconds { get; set; } = 120;
}
