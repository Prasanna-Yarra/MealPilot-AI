namespace MealPilot.Api.Services.Interfaces;

/// <summary>
/// Swiggy Instamart MCP integration. Future phase.
/// </summary>
public interface IInstamartService
{
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default);
}
