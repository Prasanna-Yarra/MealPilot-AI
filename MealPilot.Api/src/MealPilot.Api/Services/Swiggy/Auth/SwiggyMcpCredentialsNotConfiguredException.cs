namespace MealPilot.Api.Services.Swiggy.Auth;

public class SwiggyMcpCredentialsNotConfiguredException : Exception
{
    public const string SafeMessage = "Swiggy MCP credentials are not configured yet.";

    public SwiggyMcpCredentialsNotConfiguredException()
        : base(SafeMessage)
    {
    }
}
