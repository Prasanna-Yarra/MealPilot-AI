using MealPilot.Api.Configuration;
using Microsoft.Extensions.Options;

namespace MealPilot.Api.Services.Swiggy.Auth;

public class SwiggyAuthService : ISwiggyAuthService
{
    private readonly SwiggyMcpSettings _settings;

    public SwiggyAuthService(IOptions<SwiggyMcpSettings> settings)
    {
        _settings = settings.Value;
    }

    public Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.AccessToken))
        {
            throw new SwiggyMcpCredentialsNotConfiguredException();
        }

        // TODO: Replace static access-token loading with Swiggy OAuth PKCE when staging credentials arrive.
        // TODO: Add token refresh handling after real Swiggy MCP token lifecycle is exercised in staging.
        return Task.FromResult(_settings.AccessToken);
    }
}
