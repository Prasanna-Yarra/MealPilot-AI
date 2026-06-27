using MealPilot.Api.DTOs.Instamart;

namespace MealPilot.Api.Services.Commerce;

/// <summary>
/// Swiggy Instamart MCP integration.
/// </summary>
public interface IInstamartService
{
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default);

    Task<GetAddressesResponseDto> GetAddressesAsync(CancellationToken cancellationToken = default);

    Task<SearchProductsResponseDto> SearchProductsAsync(
        string addressId,
        string query,
        CancellationToken cancellationToken = default);
}
