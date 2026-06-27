using MealPilot.Api.Configuration;
using MealPilot.Api.DTOs;
using MealPilot.Api.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace MealPilot.Api.Services.Commerce;

/// <summary>
/// Placeholder for Swiggy commerce orchestration. Future phase.
/// </summary>
public class CommerceGateway : ICommerceGateway
{
    private readonly CommerceSettings _commerceSettings;
    private readonly IInstamartService _instamartService;
    private readonly IFoodService _foodService;
    private readonly IDineoutService _dineoutService;
    private readonly ILogger<CommerceGateway> _logger;

    public CommerceGateway(
        IOptions<CommerceSettings> commerceSettings,
        IInstamartService instamartService,
        IFoodService foodService,
        IDineoutService dineoutService,
        ILogger<CommerceGateway> logger)
    {
        _commerceSettings = commerceSettings.Value;
        _instamartService = instamartService;
        _foodService = foodService;
        _dineoutService = dineoutService;
        _logger = logger;
    }

    public async Task<CommerceGatewayStatusDto> GetStatusAsync(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Checking commerce gateway placeholder status.");

        return new CommerceGatewayStatusDto
        {
            Enabled = _commerceSettings.Enabled,
            InstamartAvailable = await _instamartService.IsAvailableAsync(cancellationToken),
            FoodAvailable = await _foodService.IsAvailableAsync(cancellationToken),
            DineoutAvailable = await _dineoutService.IsAvailableAsync(cancellationToken),
            Message = "Swiggy MCP commerce integrations are placeholders for a future phase."
        };
    }
}
