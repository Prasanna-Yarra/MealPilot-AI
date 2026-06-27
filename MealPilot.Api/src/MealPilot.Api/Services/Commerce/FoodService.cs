using MealPilot.Api.Services.Interfaces;

namespace MealPilot.Api.Services.Commerce;

/// <summary>
/// Placeholder for Swiggy Food MCP integration. Future phase.
/// </summary>
public class FoodService : IFoodService
{
    public Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(false);
    }
}
