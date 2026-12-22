using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FreeAIHub.Configuration;
using FreeAIHub.Models;
using Microsoft.Extensions.Options;

namespace FreeAIHub.Services.AI;

public class MultiProviderTextService : IAITextService
{
    private readonly PollinationsAIService _pollinations;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ExternalAIOptions _externalOptions;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<MultiProviderTextService> _logger;

    private static readonly Dictionary<string, (string Endpoint, string DefaultModel)> ProviderPresets =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["openai"] = ("https://api.openai.com/v1/chat/completions", "gpt-4o-mini"),
            ["groq"] = ("https://api.groq.com/openai/v1/chat/completions", "llama-3.3-70b-versatile"),
            ["openrouter"] = ("https://openrouter.ai/api/v1/chat/completions", "openai/gpt-oss-20b:free"),
            ["gemini"] = ("https://generativelanguage.googleapis.com/v1beta/openai/chat/completions", "gemini-2.5-flash")
        };

    public MultiProviderTextService(
        PollinationsAIService pollinations,
        IHttpClientFactory httpClientFactory,
        IOptions<ExternalAIOptions> externalOptions,
        IHttpContextAccessor httpContextAccessor,
        ILogger<MultiProviderTextService> logger)
    {
        _pollinations = pollinations;
        _httpClientFactory = httpClientFactory;
        _externalOptions = externalOptions.Value;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<ScriptGenerationResult> GenerateTextAsync(
        string systemPrompt,
        string userPrompt,
        string? requestedModelId = null,
        string? userApiKey = null,
        CancellationToken ct = default)
    {
        var headers = _httpContextAccessor.HttpContext?.Request.Headers;
        var requestedProvider = headers?["X-AI-Provider"].FirstOrDefault()?.Trim();
        var provider = !string.IsNullOrWhiteSpace(requestedProvider)
            ? requestedProvider.ToLowerInvariant()
            : _externalOptions.Provider.ToLowerInvariant();

        var effectiveKey = headers?["X-AI-Key"].FirstOrDefault()?.Trim();
        if (string.IsNullOrWhiteSpace(effectiveKey))
        {
            effectiveKey = userApiKey;
        }
        if (string.IsNullOrWhiteSpace(effectiveKey))
        {
            effectiveKey = _externalOptions.ApiKey;
        }

        if (provider == "pollinations" || !ProviderPresets.TryGetValue(provider, out var preset))
        {
            return await _pollinations.GenerateTextAsync(systemPrompt, userPrompt, requestedModelId, effectiveKey, ct);
        }

        if (string.IsNullOrWhiteSpace(effectiveKey))
        {
            return new ScriptGenerationResult
            {
                Success = false,
                ModelUsed = preset.DefaultModel,
                ErrorMessage = $"An API key is required for {provider.ToUpperInvariant()}. Connect your free/personal key in the API Key (BYOP) modal in the top bar or configure ExternalAI__ApiKey on the server."
            };
        }

        var overrideModel = headers?["X-AI-Model"].FirstOrDefault()?.Trim();
        var model = !string.IsNullOrWhiteSpace(overrideModel)
            ? overrideModel
            : !string.IsNullOrWhiteSpace(requestedModelId) && !requestedModelId.Contains('/')
                ? requestedModelId.Trim()
                : !string.IsNullOrWhiteSpace(_externalOptions.DefaultModel)
                    ? _externalOptions.DefaultModel
                    : preset.DefaultModel;

        var client = _httpClientFactory.CreateClient("Pollinations");
        var payload = new
        {
            model,
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            temperature = 0.7
        };

        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, preset.Endpoint);
            req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", effectiveKey);

            using var res = await client.SendAsync(req, ct);
            var body = await res.Content.ReadAsStringAsync(ct);

            if (res.StatusCode == HttpStatusCode.TooManyRequests)
            {
                return new ScriptGenerationResult
                {
                    Success = false,
                    ModelUsed = $"{provider}:{model}",
                    ErrorMessage = $"{provider.ToUpperInvariant()} rate limit (HTTP 429) reached. Please wait a moment and try again."
                };
            }

            if (res.StatusCode == HttpStatusCode.Unauthorized || res.StatusCode == HttpStatusCode.Forbidden)
            {
                return new ScriptGenerationResult
                {
                    Success = false,
                    ModelUsed = $"{provider}:{model}",
                    ErrorMessage = $"{provider.ToUpperInvariant()} rejected the API key (HTTP {(int)res.StatusCode}). Please check your key in the API Key modal."
                };
            }

            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("{Provider} returned HTTP {Status}: {Body}", provider, (int)res.StatusCode, body);
                return new ScriptGenerationResult
                {
                    Success = false,
                    ModelUsed = $"{provider}:{model}",
                    ErrorMessage = $"{provider.ToUpperInvariant()} returned HTTP {(int)res.StatusCode}. Verify the model name '{model}' and your account quota."
                };
            }

            using var doc = JsonDocument.Parse(body);
            var text = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? string.Empty;

            return new ScriptGenerationResult
            {
                Success = !string.IsNullOrWhiteSpace(text),
                ModelUsed = $"{provider}:{model}",
                Content = text.Trim(),
                ErrorMessage = string.IsNullOrWhiteSpace(text) ? "Provider returned an empty response." : null
            };
        }
        catch (TaskCanceledException)
        {
            return new ScriptGenerationResult
            {
                Success = false,
                ModelUsed = $"{provider}:{model}",
                ErrorMessage = $"{provider.ToUpperInvariant()} request timed out. Please try again."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling {Provider} text API", provider);
            return new ScriptGenerationResult
            {
                Success = false,
                ModelUsed = $"{provider}:{model}",
                ErrorMessage = $"Unable to reach {provider.ToUpperInvariant()} right now."
            };
        }
    }
}
