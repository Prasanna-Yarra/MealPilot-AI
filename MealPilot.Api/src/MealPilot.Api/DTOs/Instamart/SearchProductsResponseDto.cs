using System.Text.Json;

namespace MealPilot.Api.DTOs.Instamart;

public class SearchProductsResponseDto
{
    public JsonElement Result { get; init; }
}
