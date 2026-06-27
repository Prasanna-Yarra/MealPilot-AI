using MealPilot.Api.DTOs;

namespace MealPilot.Api.Models.Dify;

public static class DifyChatRequestMapper
{
    public static DifyChatRequest ToDifyChatRequest(
        GenerateMealPlanRequestDto request,
        string userId,
        string responseMode = "streaming")
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        return new DifyChatRequest
        {
            Inputs = new DifyChatInputs
            {
                PantryItems = request.Pantry,
                NutritionGoal = request.NutritionGoal,
                Cuisine = request.Cuisine,
                Budget = request.Budget,
                CookingTime = request.CookingTime,
                FamilySize = request.FamilySize
            },
            Query = request.UserMessage,
            ResponseMode = responseMode,
            User = userId
        };
    }
}
