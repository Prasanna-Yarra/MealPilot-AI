using MealPilot.Api.Services.Interfaces;

namespace MealPilot.Api.Services.Commerce;

/// <summary>
/// Placeholder for Swiggy Dineout MCP integration. Future phase.
/// </summary>
public class DineoutService : IDineoutService
{
    public Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(false);
    }
}
