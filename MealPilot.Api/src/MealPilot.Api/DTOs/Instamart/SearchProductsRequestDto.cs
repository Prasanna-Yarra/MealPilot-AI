using System.ComponentModel.DataAnnotations;

namespace MealPilot.Api.DTOs.Instamart;

public class SearchProductsRequestDto
{
    [Required]
    public string AddressId { get; init; } = string.Empty;

    [Required]
    public string Query { get; init; } = string.Empty;
}
