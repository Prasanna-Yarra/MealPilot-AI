namespace MealPilot.Api.Services.Interfaces;

/// <summary>
/// Swiggy Food MCP integration. Future phase.
/// </summary>
public interface IFoodService
{
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default);
}
