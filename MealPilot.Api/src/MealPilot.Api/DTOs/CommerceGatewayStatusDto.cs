namespace MealPilot.Api.DTOs;

public class CommerceGatewayStatusDto
{
    public bool Enabled { get; init; }

    public bool InstamartAvailable { get; init; }

    public bool FoodAvailable { get; init; }

    public bool DineoutAvailable { get; init; }

    public string Message { get; init; } = string.Empty;
}
