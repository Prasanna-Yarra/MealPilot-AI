using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Net;
using MealPilot.Api.Common;
using MealPilot.Api.Services.Swiggy.Auth;

namespace MealPilot.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private const string ElapsedMillisecondsHeaderName = "X-Elapsed-Milliseconds";

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[ElapsedMillisecondsHeaderName] =
                stopwatch.ElapsedMilliseconds.ToString();

            return Task.CompletedTask;
        });

        try
        {
            _logger.LogInformation(
                "Handling request {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
        finally
        {
            stopwatch.Stop();

            _logger.LogInformation(
                "Completed request {Method} {Path} with status {StatusCode} in {ElapsedMilliseconds}ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        _logger.LogError(
            exception,
            "Unhandled exception while processing {Method} {Path}",
            context.Request.Method,
            context.Request.Path);

        if (context.Response.HasStarted)
        {
            _logger.LogWarning(
                "The response has already started for {Method} {Path}. Skipping exception response rewrite.",
                context.Request.Method,
                context.Request.Path);

            ExceptionDispatchInfo.Capture(exception).Throw();
        }

        var statusCode = GetStatusCode(exception);

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = ApiResponse<object>.Fail(GetErrorMessage(exception));

        await context.Response.WriteAsJsonAsync(response);
    }

    private static int GetStatusCode(Exception exception)
    {
        return exception switch
        {
            HttpRequestException { StatusCode: not null } httpRequestException =>
                (int)httpRequestException.StatusCode.Value,
            SwiggyMcpCredentialsNotConfiguredException => (int)HttpStatusCode.ServiceUnavailable,
            ArgumentException => (int)HttpStatusCode.BadRequest,
            InvalidOperationException => (int)HttpStatusCode.BadRequest,
            _ => (int)HttpStatusCode.InternalServerError
        };
    }

    private static string GetErrorMessage(Exception exception)
    {
        return exception switch
        {
            SwiggyMcpCredentialsNotConfiguredException => SwiggyMcpCredentialsNotConfiguredException.SafeMessage,
            _ => "An unexpected error occurred while processing the request."
        };
    }
}
