using MealPilot.Api.Common;
using MealPilot.Api.DTOs.Instamart;
using MealPilot.Api.Services.Commerce;
using Microsoft.AspNetCore.Mvc;

namespace MealPilot.Api.Controllers;

[ApiController]
[Route("api/v1/instamart")]
public class InstamartController : ControllerBase
{
    private readonly IInstamartService _instamartService;
    private readonly ILogger<InstamartController> _logger;

    public InstamartController(
        IInstamartService instamartService,
        ILogger<InstamartController> logger)
    {
        _instamartService = instamartService;
        _logger = logger;
    }

    [HttpGet("addresses")]
    [EndpointSummary("Get Instamart saved addresses")]
    [EndpointDescription("Test endpoint for Swiggy MCP Instamart get_addresses. Requires Swiggy MCP staging credentials configured on the backend.")]
    [ProducesResponseType(typeof(ApiResponse<GetAddressesResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetAddresses(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Executing Instamart get addresses test endpoint.");

        var response = await _instamartService.GetAddressesAsync(cancellationToken);

        return Ok(ApiResponse<GetAddressesResponseDto>.Ok(
            response,
            "Instamart addresses retrieved successfully."));
    }

    [HttpPost("search-products")]
    [EndpointSummary("Search Instamart products")]
    [EndpointDescription("Test endpoint for Swiggy MCP Instamart search_products. Requires Swiggy MCP staging credentials configured on the backend. Supported parameters are addressId and query.")]
    [ProducesResponseType(typeof(ApiResponse<SearchProductsResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> SearchProducts(
        SearchProductsRequestDto request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Executing Instamart search products test endpoint.");

        var response = await _instamartService.SearchProductsAsync(
            request.AddressId,
            request.Query,
            cancellationToken);

        return Ok(ApiResponse<SearchProductsResponseDto>.Ok(
            response,
            "Instamart products retrieved successfully."));
    }
}
