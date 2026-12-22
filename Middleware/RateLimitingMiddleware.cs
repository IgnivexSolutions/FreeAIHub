using System.Collections.Concurrent;
using FreeAIHub.Configuration;
using Microsoft.Extensions.Options;

namespace FreeAIHub.Middleware;

public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly RateLimitingOptions _options;
    private readonly ILogger<RateLimitingMiddleware> _logger;

    private static readonly ConcurrentDictionary<string, Queue<DateTimeOffset>> GeneralHits = new();
    private static readonly ConcurrentDictionary<string, Queue<DateTimeOffset>> AiHits = new();

    public RateLimitingMiddleware(
        RequestDelegate next,
        IOptions<RateLimitingOptions> options,
        ILogger<RateLimitingMiddleware> logger)
    {
        _next = next;
        _options = options.Value;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Skip static assets and health check
        if (path.StartsWith("/css") || path.StartsWith("/js") || path.StartsWith("/images") || path.Equals("/health", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var now = DateTimeOffset.UtcNow;

        if (!AllowRequest(GeneralHits, ip, now, TimeSpan.FromMinutes(1), _options.MaxRequestsPerMinutePerIp))
        {
            _logger.LogWarning("General rate limit exceeded for IP {Ip} on {Path}", ip, path);
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            await context.Response.WriteAsync("Too many requests. Please wait a minute before trying again.");
            return;
        }

        var isAiGeneration = HttpMethods.IsPost(context.Request.Method) &&
            (path.StartsWith("/ai-", StringComparison.OrdinalIgnoreCase) ||
             path.StartsWith("/api/video/generate", StringComparison.OrdinalIgnoreCase));

        // If user supplies their own Pollinations BYOP key header, allow higher personal quota
        var hasByopKey = context.Request.Headers.ContainsKey("X-Pollinations-Key");
        if (isAiGeneration && !hasByopKey)
        {
            if (!AllowRequest(AiHits, ip, now, TimeSpan.FromHours(1), _options.MaxAiGenerationsPerHourPerIp))
            {
                _logger.LogWarning("AI hourly quota exceeded for IP {Ip} on {Path}", ip, path);
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    error = "Hourly free AI generation quota reached for this IP. Wait a little while or connect your own Pollinations API key (BYOP)."
                });
                return;
            }
        }

        await _next(context);
    }

    private static bool AllowRequest(
        ConcurrentDictionary<string, Queue<DateTimeOffset>> store,
        string key,
        DateTimeOffset now,
        TimeSpan window,
        int limit)
    {
        var queue = store.GetOrAdd(key, _ => new Queue<DateTimeOffset>());
        lock (queue)
        {
            while (queue.Count > 0 && now - queue.Peek() > window)
            {
                queue.Dequeue();
            }

            if (queue.Count >= limit)
            {
                return false;
            }

            queue.Enqueue(now);
            return true;
        }
    }
}
