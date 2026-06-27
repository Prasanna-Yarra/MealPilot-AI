using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using MealPilot.Api.Configuration;
using MealPilot.Api.DTOs;
using MealPilot.Api.Models.Dify;
using MealPilot.Api.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace MealPilot.Api.Services.Dify;

public class DifyService : IDifyService
{
    public const string HttpClientName = "Dify";

    private static readonly JsonSerializerOptions StreamJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly DifySettings _difySettings;
    private readonly ApplicationSettings _applicationSettings;
    private readonly ILogger<DifyService> _logger;

    public DifyService(
        IHttpClientFactory httpClientFactory,
        IOptions<DifySettings> difySettings,
        IOptions<ApplicationSettings> applicationSettings,
        ILogger<DifyService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _difySettings = difySettings.Value;
        _applicationSettings = applicationSettings.Value;
        _logger = logger;
    }

    public async Task<string> GenerateMealPlanAsync(
        GenerateMealPlanRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(_difySettings.ApiKey))
        {
            throw new InvalidOperationException("Dify API key is not configured.");
        }

        if (string.IsNullOrWhiteSpace(_difySettings.ChatMessagesUrl))
        {
            throw new InvalidOperationException("Dify chat messages URL is not configured.");
        }

        var difyRequest = DifyChatRequestMapper.ToDifyChatRequest(request, _difySettings.UserId);

        _logger.LogInformation(
            "Sending meal plan request to Dify for user {UserId} via {ApplicationName}",
            _difySettings.UserId,
            _applicationSettings.ApplicationName);

        var httpClient = _httpClientFactory.CreateClient(HttpClientName);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, _difySettings.ChatMessagesUrl)
        {
            Content = JsonContent.Create(difyRequest)
        };

        httpRequest.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", _difySettings.ApiKey);
        httpRequest.Content.Headers.ContentType =
            new MediaTypeHeaderValue("application/json");

        using var response = await httpClient.SendAsync(
            httpRequest,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError(
                "Dify request failed with status {StatusCode}",
                (int)response.StatusCode);

            throw new HttpRequestException(
                $"Dify failed: {(int)response.StatusCode}",
                null,
                response.StatusCode);
        }

        if (response.Content is null)
        {
            throw new InvalidOperationException("No response body from Dify");
        }

        var answer = await ReadStreamAnswerAsync(response, cancellationToken);

        _logger.LogInformation(
            "Successfully received Dify meal plan response for user {UserId}",
            _difySettings.UserId);

        return answer;
    }

    private async Task<string> ReadStreamAnswerAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        var buffer = string.Empty;
        var streamedAnswer = string.Empty;
        var finalCandidate = string.Empty;

        var readBuffer = new char[8192];

        while (true)
        {
            var charsRead = await reader.ReadAsync(readBuffer, cancellationToken);

            if (charsRead == 0)
            {
                break;
            }

            buffer += new string(readBuffer, 0, charsRead);

            var lines = buffer.Split(["\r\n", "\n", "\r"], StringSplitOptions.None);
            buffer = lines[^1];

            for (var i = 0; i < lines.Length - 1; i++)
            {
                ProcessSseLine(lines[i], ref streamedAnswer, ref finalCandidate);
            }
        }

        if (!string.IsNullOrEmpty(buffer))
        {
            ProcessSseLine(buffer, ref streamedAnswer, ref finalCandidate);
        }

        if (IsValidJsonAnswer(finalCandidate))
        {
            return finalCandidate;
        }

        if (IsValidJsonAnswer(streamedAnswer))
        {
            return streamedAnswer;
        }

        var merged = !string.IsNullOrEmpty(streamedAnswer) ? streamedAnswer : finalCandidate;

        if (string.IsNullOrEmpty(merged))
        {
            throw new InvalidOperationException("No answer received from Dify");
        }

        return merged;
    }

    private void ProcessSseLine(
        string line,
        ref string streamedAnswer,
        ref string finalCandidate)
    {
        if (!line.StartsWith("data:", StringComparison.Ordinal))
        {
            return;
        }

        var jsonText = line["data:".Length..].TrimStart();

        if (string.IsNullOrWhiteSpace(jsonText) || jsonText == "[DONE]")
        {
            return;
        }

        try
        {
            var eventData = JsonSerializer.Deserialize<DifyStreamEvent>(jsonText, StreamJsonOptions);

            if (eventData is null)
            {
                return;
            }

            if (eventData.IsMessageEvent)
            {
                streamedAnswer += eventData.Answer ?? string.Empty;
            }

            var outputText = eventData.GetOutputText();

            if (!string.IsNullOrEmpty(outputText))
            {
                finalCandidate = outputText;
            }
        }
        catch (JsonException)
        {
            // Ignore incomplete SSE chunks, matching Angular behavior.
        }
    }

    internal static bool IsValidJsonAnswer(string? text)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            var cleaned = text
                .Replace("```json", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("```", string.Empty, StringComparison.Ordinal)
                .Trim();

            var firstBrace = cleaned.IndexOf('{');
            var lastBrace = cleaned.LastIndexOf('}');

            if (firstBrace == -1 || lastBrace == -1 || lastBrace <= firstBrace)
            {
                return false;
            }

            JsonDocument.Parse(cleaned[firstBrace..(lastBrace + 1)]);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
