using MealPilot.Api.DTOs;

namespace MealPilot.Api.Services.Interfaces;

public interface IDifyService
{
    Task<string> GenerateMealPlanAsync(
        GenerateMealPlanRequestDto request,
        CancellationToken cancellationToken = default);
}
