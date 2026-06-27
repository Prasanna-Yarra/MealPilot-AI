using MealPilot.Api.Services.Interfaces;

namespace MealPilot.Api.Services.Commerce;

/// <summary>
/// Placeholder for Swiggy Instamart MCP integration. Future phase.
/// </summary>
public class InstamartService : IInstamartService
{
    public Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(false);
    }
}
