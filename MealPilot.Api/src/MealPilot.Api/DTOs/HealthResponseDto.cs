namespace MealPilot.Api.DTOs;

public class HealthResponseDto
{
    public string Status { get; init; } = string.Empty;

    public string Service { get; init; } = string.Empty;

    public DateTimeOffset TimestampUtc { get; init; }

    public string Version { get; init; } = string.Empty;
}
