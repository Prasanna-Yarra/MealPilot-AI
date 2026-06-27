namespace MealPilot.Api.Services.Interfaces;

/// <summary>
/// Swiggy Dineout MCP integration. Future phase.
/// </summary>
public interface IDineoutService
{
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default);
}
