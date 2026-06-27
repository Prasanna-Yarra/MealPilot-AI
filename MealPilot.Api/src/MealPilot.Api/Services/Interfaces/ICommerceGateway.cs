using MealPilot.Api.DTOs;

namespace MealPilot.Api.Services.Interfaces;

/// <summary>
/// Facade for Swiggy commerce capabilities (Instamart, Food, Dineout). Future phase.
/// </summary>
public interface ICommerceGateway
{
    Task<CommerceGatewayStatusDto> GetStatusAsync(
        CancellationToken cancellationToken = default);
}
