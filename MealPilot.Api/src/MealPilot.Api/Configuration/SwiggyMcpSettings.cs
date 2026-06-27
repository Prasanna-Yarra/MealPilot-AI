namespace MealPilot.Api.Configuration;

public class SwiggyMcpSettings
{
    public const string SectionName = "SwiggyMcp";

    public string BaseUrl { get; set; } = string.Empty;

    public string InstamartEndpoint { get; set; } = string.Empty;

    public string ClientId { get; set; } = string.Empty;

    public string ClientSecret { get; set; } = string.Empty;

    public string RedirectUri { get; set; } = string.Empty;

    public string AccessToken { get; set; } = string.Empty;
}
