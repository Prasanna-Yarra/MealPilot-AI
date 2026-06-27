using System.Reflection;
using MealPilot.Api.Common;
using MealPilot.Api.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace MealPilot.Api.Controllers;

[ApiController]
public class HealthController : ControllerBase
{
    [HttpGet("health")]
    [HttpGet("api/v1/health")]
    public IActionResult Get()
    {
        var health = new HealthResponseDto
        {
            Status = "Healthy",
            Service = "MealPilot.Api",
            TimestampUtc = DateTimeOffset.UtcNow,
            Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "unknown"
        };

        return Ok(ApiResponse<HealthResponseDto>.Ok(health, "MealPilot API is healthy."));
    }
}
