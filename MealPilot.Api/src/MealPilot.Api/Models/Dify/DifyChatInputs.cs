using System.Text.Json.Serialization;

namespace MealPilot.Api.Models.Dify;

public class DifyChatInputs
{
    [JsonPropertyName("pantry_items")]
    public string PantryItems { get; set; } = string.Empty;

    [JsonPropertyName("nutrition_goal")]
    public string NutritionGoal { get; set; } = string.Empty;

    [JsonPropertyName("cuisine")]
    public string Cuisine { get; set; } = string.Empty;

    [JsonPropertyName("budget")]
    public int Budget { get; set; }

    [JsonPropertyName("cooking_time")]
    public int CookingTime { get; set; }

    [JsonPropertyName("family_size")]
    public int FamilySize { get; set; }
}
