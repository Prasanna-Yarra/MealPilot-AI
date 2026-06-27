namespace MealPilot.Api.DTOs;

public class GenerateMealPlanRequestDto
{
    public string Pantry { get; set; } = string.Empty;

    public string NutritionGoal { get; set; } = string.Empty;

    public string Cuisine { get; set; } = string.Empty;

    public int Budget { get; set; }

    public int CookingTime { get; set; }

    public int FamilySize { get; set; }

    public string UserMessage { get; set; } = string.Empty;
}
