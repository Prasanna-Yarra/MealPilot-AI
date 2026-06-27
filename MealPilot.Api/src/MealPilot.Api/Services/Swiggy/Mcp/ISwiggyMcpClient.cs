namespace MealPilot.Api.Services.Swiggy.Mcp;

public interface ISwiggyMcpClient
{
    Task<TResponse> CallToolAsync<TResponse>(
        string endpoint,
        string toolName,
        object arguments,
        CancellationToken cancellationToken);
}
