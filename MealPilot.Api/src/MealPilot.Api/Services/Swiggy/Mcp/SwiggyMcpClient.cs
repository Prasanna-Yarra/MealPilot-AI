using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using MealPilot.Api.Services.Swiggy.Auth;

namespace MealPilot.Api.Services.Swiggy.Mcp;

public class SwiggyMcpClient : ISwiggyMcpClient
{
    public const string HttpClientName = "SwiggyMcp";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ISwiggyAuthService _authService;
    private readonly ILogger<SwiggyMcpClient> _logger;

    public SwiggyMcpClient(
        IHttpClientFactory httpClientFactory,
        ISwiggyAuthService authService,
        ILogger<SwiggyMcpClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _authService = authService;
        _logger = logger;
    }

    public async Task<TResponse> CallToolAsync<TResponse>(
        string endpoint,
        string toolName,
        object arguments,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
        {
            throw new ArgumentException("Swiggy MCP endpoint is required.", nameof(endpoint));
        }

        if (string.IsNullOrWhiteSpace(toolName))
        {
            throw new ArgumentException("Swiggy MCP tool name is required.", nameof(toolName));
        }

        var accessToken = await _authService.GetAccessTokenAsync(cancellationToken);
        var httpClient = _httpClientFactory.CreateClient(HttpClientName);

        // TODO: Validate real MCP response schema and transport envelope once staging credentials are available.
        var requestBody = new
        {
            jsonrpc = "2.0",
            id = Guid.NewGuid().ToString("N"),
            method = "tools/call",
            @params = new
            {
                name = toolName,
                arguments
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = JsonContent.Create(requestBody)
        };

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        _logger.LogInformation(
            "Calling Swiggy MCP tool {ToolName} at endpoint {Endpoint}",
            toolName,
            endpoint);

        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError(
                "Swiggy MCP tool {ToolName} failed with status {StatusCode}",
                toolName,
                (int)response.StatusCode);

            throw new HttpRequestException(
                $"Swiggy MCP request failed: {(int)response.StatusCode}",
                null,
                response.StatusCode);
        }

        var jsonRpcResponse = await response.Content.ReadFromJsonAsync<JsonRpcToolResponse>(
            JsonOptions,
            cancellationToken);

        if (jsonRpcResponse is null)
        {
            throw new InvalidOperationException("Swiggy MCP returned an empty response.");
        }

        if (jsonRpcResponse.Error.ValueKind is not JsonValueKind.Undefined and not JsonValueKind.Null)
        {
            _logger.LogError("Swiggy MCP tool {ToolName} returned a JSON-RPC error.", toolName);
            throw new InvalidOperationException("Swiggy MCP returned an error response.");
        }

        if (jsonRpcResponse.Result.ValueKind is JsonValueKind.Undefined)
        {
            throw new InvalidOperationException("Swiggy MCP response did not include a result.");
        }

        var resultJson = jsonRpcResponse.Result.GetRawText();
        var result = JsonSerializer.Deserialize<TResponse>(resultJson, JsonOptions);

        return result ?? throw new InvalidOperationException("Unable to parse Swiggy MCP result.");
    }

    private sealed class JsonRpcToolResponse
    {
        public JsonElement Result { get; init; }

        public JsonElement Error { get; init; }
    }
}
