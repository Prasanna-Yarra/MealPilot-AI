using MealPilot.Api.Configuration;
using MealPilot.Api.DTOs.Instamart;
using MealPilot.Api.Services.Swiggy.Mcp;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace MealPilot.Api.Services.Commerce;

/// <summary>
/// Swiggy Instamart MCP integration.
/// </summary>
public class InstamartService : IInstamartService
{
    private const string GetAddressesToolName = "get_addresses";
    private const string SearchProductsToolName = "search_products";

    private readonly SwiggyMcpSettings _settings;
    private readonly ISwiggyMcpClient _mcpClient;
    private readonly ILogger<InstamartService> _logger;

    public InstamartService(
        IOptions<SwiggyMcpSettings> settings,
        ISwiggyMcpClient mcpClient,
        ILogger<InstamartService> logger)
    {
        _settings = settings.Value;
        _mcpClient = mcpClient;
        _logger = logger;
    }

    public Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default)
    {
        var isAvailable = !string.IsNullOrWhiteSpace(_settings.BaseUrl)
            && !string.IsNullOrWhiteSpace(_settings.InstamartEndpoint);

        return Task.FromResult(isAvailable);
    }

    public async Task<GetAddressesResponseDto> GetAddressesAsync(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Requesting Instamart addresses from Swiggy MCP.");

        var result = await _mcpClient.CallToolAsync<JsonElement>(
            _settings.InstamartEndpoint,
            GetAddressesToolName,
            new { },
            cancellationToken);

        return new GetAddressesResponseDto
        {
            Result = result
        };
    }

    public async Task<SearchProductsResponseDto> SearchProductsAsync(
        string addressId,
        string query,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(addressId))
        {
            throw new ArgumentException("Address ID is required.", nameof(addressId));
        }

        if (string.IsNullOrWhiteSpace(query))
        {
            throw new ArgumentException("Search query is required.", nameof(query));
        }

        _logger.LogInformation("Searching Instamart products through Swiggy MCP.");

        var result = await _mcpClient.CallToolAsync<JsonElement>(
            _settings.InstamartEndpoint,
            SearchProductsToolName,
            new
            {
                addressId,
                query
            },
            cancellationToken);

        return new SearchProductsResponseDto
        {
            Result = result
        };
    }
}
