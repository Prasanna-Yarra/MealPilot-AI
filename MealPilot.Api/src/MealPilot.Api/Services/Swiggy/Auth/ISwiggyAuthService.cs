namespace MealPilot.Api.Services.Swiggy.Auth;

public interface ISwiggyAuthService
{
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);
}
