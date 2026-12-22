using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FreeAIHub.Configuration;
using FreeAIHub.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace FreeAIHub.Services.AI;

public class PollinationsAIService : IModelCatalogService, IAITextService, IAIImageService, IAIVideoService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly PollinationsOptions _options;
    private readonly IMemoryCache _cache;
    private readonly ILogger<PollinationsAIService> _logger;

    private static readonly ConcurrentDictionary<string, VideoJobStatus> VideoJobs = new();

    public PollinationsAIService(
        IHttpClientFactory httpClientFactory,
        IOptions<PollinationsOptions> options,
        IMemoryCache cache,
        ILogger<PollinationsAIService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _cache = cache;
        _logger = logger;
    }

    private string? ResolveApiKey(string? userApiKey)
    {
        if (!string.IsNullOrWhiteSpace(userApiKey)) return userApiKey.Trim();
        if (!string.IsNullOrWhiteSpace(_options.ApiKey)) return _options.ApiKey.Trim();
        var envKey = Environment.GetEnvironmentVariable("POLLINATIONS_API_KEY");
        return string.IsNullOrWhiteSpace(envKey) ? null : envKey.Trim();
    }

    public async Task<List<AIModelInfo>> GetModelsByModalityAsync(string modality, CancellationToken ct = default)
    {
        var normalized = modality.Trim().ToLowerInvariant();
        var cacheKey = $"pollinations-models-{normalized}";

        if (_cache.TryGetValue(cacheKey, out List<AIModelInfo>? cached) && cached is not null)
        {
            return cached;
        }

        var client = _httpClientFactory.CreateClient("Pollinations");
        var endpoints = normalized switch
        {
            "text" => new[] { "/text/models", "/v1/models" },
            "image" => new[] { "/image/models", "/v1/models" },
            "video" => new[] { "/video/models", "/v1/models" },
            _ => new[] { "/v1/models" }
        };

        var models = new List<AIModelInfo>();
        foreach (var endpoint in endpoints)
        {
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, $"{_options.BaseUrl.TrimEnd('/')}{endpoint}");
                var key = ResolveApiKey(null);
                if (!string.IsNullOrEmpty(key))
                {
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
                }

                using var res = await client.SendAsync(req, ct);
                if (!res.IsSuccessStatusCode) continue;

                var json = await res.Content.ReadAsStringAsync(ct);
                var parsed = ParseModelsJson(json, normalized);
                if (parsed.Count > 0)
                {
                    models = parsed;
                    break;
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogWarning(ex, "Model discovery failed on {Endpoint} for modality {Modality}", endpoint, normalized);
            }
        }

        _cache.Set(cacheKey, models, TimeSpan.FromMinutes(Math.Max(1, _options.ModelCacheMinutes)));
        return models;
    }

    public async Task<AIModelInfo?> SelectBestFreeModelAsync(
        string modality,
        string? requestedModelId = null,
        bool allowPaidWithByop = false,
        CancellationToken ct = default)
    {
        var models = await GetModelsByModalityAsync(modality, ct);
        if (models.Count == 0) return null;

        if (!string.IsNullOrWhiteSpace(requestedModelId))
        {
            var match = models.FirstOrDefault(m => m.Id.Equals(requestedModelId.Trim(), StringComparison.OrdinalIgnoreCase));
            if (match is not null && (match.IsFree || allowPaidWithByop))
            {
                return match;
            }
        }

        var freeModel = models.FirstOrDefault(m => m.IsFree && !m.PaidOnly);
        if (freeModel is not null) return freeModel;

        return allowPaidWithByop ? models.FirstOrDefault() : null;
    }

    public async Task<ScriptGenerationResult> GenerateTextAsync(
        string systemPrompt,
        string userPrompt,
        string? requestedModelId = null,
        string? userApiKey = null,
        CancellationToken ct = default)
    {
        var apiKey = ResolveApiKey(userApiKey);
        var hasByop = !string.IsNullOrWhiteSpace(userApiKey);
        var models = await GetModelsByModalityAsync("text", ct);
        var selected = await SelectBestFreeModelAsync("text", requestedModelId, hasByop, ct);

        // If catalog returned nothing or no free model was explicitly tagged, try configured default or 'openai' alias
        var modelId = selected?.Id
            ?? (!string.IsNullOrWhiteSpace(requestedModelId) ? requestedModelId.Trim() : null)
            ?? (!string.IsNullOrWhiteSpace(_options.DefaultTextModel) ? _options.DefaultTextModel : "openai");

        var client = _httpClientFactory.CreateClient("Pollinations");
        var payload = new
        {
            model = modelId,
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            temperature = 0.7
        };

        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, $"{_options.BaseUrl.TrimEnd('/')}/v1/chat/completions");
            req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            if (!string.IsNullOrEmpty(apiKey))
            {
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            }

            using var res = await client.SendAsync(req, ct);
            var body = await res.Content.ReadAsStringAsync(ct);

            if (res.StatusCode == HttpStatusCode.TooManyRequests)
            {
                return new ScriptGenerationResult
                {
                    Success = false,
                    ModelUsed = modelId,
                    ErrorMessage = "The AI provider rate limit (HTTP 429) was reached. Please wait a moment and try again, or connect your own Pollinations API key."
                };
            }

            if ((res.StatusCode == HttpStatusCode.Unauthorized || res.StatusCode == HttpStatusCode.Forbidden) && string.IsNullOrEmpty(apiKey))
            {
                // Fall back to Pollinations' keyless classic text endpoint when no API key is configured
                var fallbackPayload = new
                {
                    messages = new[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = userPrompt }
                    },
                    model = "openai",
                    @private = true
                };
                using var fbRes = await client.PostAsync(
                    _options.FallbackTextBaseUrl.TrimEnd('/'),
                    new StringContent(JsonSerializer.Serialize(fallbackPayload), Encoding.UTF8, "application/json"),
                    ct);

                if (fbRes.IsSuccessStatusCode)
                {
                    var fbText = (await fbRes.Content.ReadAsStringAsync(ct)).Trim();
                    if (!string.IsNullOrWhiteSpace(fbText))
                    {
                        return new ScriptGenerationResult
                        {
                            Success = true,
                            ModelUsed = "openai (pollinations-classic-free)",
                            Content = fbText
                        };
                    }
                }

                return new ScriptGenerationResult
                {
                    Success = false,
                    ModelUsed = modelId,
                    ErrorMessage = "Pollinations API authentication is required for this endpoint. Configure POLLINATIONS_API_KEY on the server or connect your own Pollinations key (BYOP) in the panel."
                };
            }

            if (res.StatusCode == HttpStatusCode.Unauthorized || res.StatusCode == HttpStatusCode.Forbidden)
            {
                return new ScriptGenerationResult
                {
                    Success = false,
                    ModelUsed = modelId,
                    ErrorMessage = "Pollinations API key was rejected (HTTP 401/403). Please verify your key."
                };
            }

            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("Pollinations text API error {Status}: {Body}", (int)res.StatusCode, body);
                return new ScriptGenerationResult
                {
                    Success = false,
                    ModelUsed = modelId,
                    ErrorMessage = $"AI provider returned HTTP {(int)res.StatusCode}. {(models.Count == 0 ? "Model catalog could not be reached." : "Try selecting a different available model.")}"
                };
            }

            using var doc = JsonDocument.Parse(body);
            var text = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(text))
            {
                return new ScriptGenerationResult
                {
                    Success = false,
                    ModelUsed = modelId,
                    ErrorMessage = "The AI provider returned an empty response. Please try again."
                };
            }

            return new ScriptGenerationResult
            {
                Success = true,
                ModelUsed = modelId,
                Content = text.Trim()
            };
        }
        catch (TaskCanceledException)
        {
            return new ScriptGenerationResult
            {
                Success = false,
                ModelUsed = modelId,
                ErrorMessage = "The AI text request timed out. Try reducing the script length or trying again shortly."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during Pollinations text generation");
            return new ScriptGenerationResult
            {
                Success = false,
                ModelUsed = modelId,
                ErrorMessage = "Unable to reach the AI text provider right now. Please try again later."
            };
        }
    }

    public async Task<ImageGenerationResult> GenerateImagesAsync(
        ImageRequest request,
        string? userApiKey = null,
        CancellationToken ct = default)
    {
        var apiKey = ResolveApiKey(userApiKey);
        var hasByop = !string.IsNullOrWhiteSpace(userApiKey);
        var selected = await SelectBestFreeModelAsync("image", request.ModelId, hasByop, ct);
        var modelId = selected?.Id
            ?? (!string.IsNullOrWhiteSpace(request.ModelId) ? request.ModelId.Trim() : null)
            ?? (!string.IsNullOrWhiteSpace(_options.DefaultImageModel) ? _options.DefaultImageModel : "flux");

        var (width, height) = ParseDimensions(request.AspectRatio, request.Resolution);
        var finalPrompt = BuildImagePrompt(request);
        var client = _httpClientFactory.CreateClient("Pollinations");
        var urls = new List<string>();
        var baseRandom = Random.Shared.Next(1000, 999999);

        for (int i = 0; i < request.Count; i++)
        {
            var seed = baseRandom + i;
            var encodedPrompt = Uri.EscapeDataString(finalPrompt);
            var primaryUrl = $"{_options.BaseUrl.TrimEnd('/')}/image/{encodedPrompt}?width={width}&height={height}&seed={seed}&model={Uri.EscapeDataString(modelId)}";
            if (!string.IsNullOrWhiteSpace(request.NegativePrompt))
            {
                primaryUrl += $"&negative_prompt={Uri.EscapeDataString(request.NegativePrompt.Trim())}";
            }

            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, primaryUrl);
                if (!string.IsNullOrEmpty(apiKey))
                {
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                }

                using var res = await client.SendAsync(req, ct);

                // If gen.pollinations.ai requires auth and no key is set, try classic free image.pollinations.ai endpoint
                HttpResponseMessage effectiveRes = res;
                if ((res.StatusCode == HttpStatusCode.Unauthorized || res.StatusCode == HttpStatusCode.Forbidden) && string.IsNullOrEmpty(apiKey))
                {
                    var fallbackUrl = $"{_options.FallbackImageBaseUrl.TrimEnd('/')}/prompt/{encodedPrompt}?width={width}&height={height}&seed={seed}&model={Uri.EscapeDataString(modelId)}&nologo=true";
                    effectiveRes = await client.GetAsync(fallbackUrl, ct);
                }

                if (effectiveRes.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    return new ImageGenerationResult
                    {
                        Success = false,
                        ModelUsed = modelId,
                        EnhancedPromptUsed = finalPrompt,
                        ErrorMessage = "Image provider rate limit (HTTP 429) reached. Please wait a moment or use your own Pollinations API key."
                    };
                }

                if (!effectiveRes.IsSuccessStatusCode)
                {
                    return new ImageGenerationResult
                    {
                        Success = false,
                        ModelUsed = modelId,
                        EnhancedPromptUsed = finalPrompt,
                        ErrorMessage = $"Image generation failed with HTTP {(int)effectiveRes.StatusCode}. Try a different model or check API key configuration."
                    };
                }

                var contentType = effectiveRes.Content.Headers.ContentType?.MediaType ?? "image/jpeg";
                if (!contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                {
                    return new ImageGenerationResult
                    {
                        Success = false,
                        ModelUsed = modelId,
                        EnhancedPromptUsed = finalPrompt,
                        ErrorMessage = "Provider did not return an image file."
                    };
                }

                var bytes = await effectiveRes.Content.ReadAsByteArrayAsync(ct);
                urls.Add($"data:{contentType};base64,{Convert.ToBase64String(bytes)}");
            }
            catch (TaskCanceledException)
            {
                return new ImageGenerationResult
                {
                    Success = false,
                    ModelUsed = modelId,
                    EnhancedPromptUsed = finalPrompt,
                    ErrorMessage = "Image generation timed out. Try a smaller resolution or fewer images."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Image generation error");
                return new ImageGenerationResult
                {
                    Success = false,
                    ModelUsed = modelId,
                    EnhancedPromptUsed = finalPrompt,
                    ErrorMessage = "Unable to reach the image generation provider right now."
                };
            }
        }

        return new ImageGenerationResult
        {
            Success = true,
            ModelUsed = modelId,
            EnhancedPromptUsed = finalPrompt,
            ImageDataUrls = urls,
            LimitationsNote = $"Generated at {width}x{height} using model '{modelId}'. Output resolution and quality depend on provider limits; 4K upscaling is not claimed."
        };
    }

    public async Task<VideoJobStatus> StartVideoJobAsync(
        VideoRequest request,
        string? userApiKey = null,
        CancellationToken ct = default)
    {
        var apiKey = ResolveApiKey(userApiKey);
        var hasByop = !string.IsNullOrWhiteSpace(userApiKey);
        var videoModels = await GetModelsByModalityAsync("video", ct);

        // Strictly check for an eligible free video model unless user explicitly connected BYOP
        var freeVideoModel = videoModels.FirstOrDefault(m =>
            (string.IsNullOrWhiteSpace(request.ModelId) || m.Id.Equals(request.ModelId, StringComparison.OrdinalIgnoreCase))
            && m.IsFree && !m.PaidOnly);

        var selectedModel = freeVideoModel ?? (hasByop
            ? videoModels.FirstOrDefault(m => string.IsNullOrWhiteSpace(request.ModelId) || m.Id.Equals(request.ModelId, StringComparison.OrdinalIgnoreCase))
            : null);

        if (selectedModel is null)
        {
            return new VideoJobStatus
            {
                JobId = Guid.NewGuid().ToString("N"),
                Status = "unavailable",
                ProgressPercent = 0,
                ErrorMessage = "Free AI video generation is temporarily unavailable. Try again later or use our storyboard video maker."
            };
        }

        var jobId = Guid.NewGuid().ToString("N");
        var job = new VideoJobStatus
        {
            JobId = jobId,
            Status = "queued",
            ProgressPercent = 10,
            ModelUsed = selectedModel.Id
        };
        VideoJobs[jobId] = job;

        // Run asynchronous video request without blocking the HTTP request thread
        _ = Task.Run(async () =>
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(Math.Max(60, _options.RequestTimeoutSeconds)));
            try
            {
                job.Status = "processing";
                job.ProgressPercent = 35;

                var client = _httpClientFactory.CreateClient("Pollinations");
                var promptWithStyle = $"{request.Prompt.Trim()}, {request.Style} style, {request.AspectRatio} aspect ratio";
                var url = $"{_options.BaseUrl.TrimEnd('/')}/video/{Uri.EscapeDataString(promptWithStyle)}?model={Uri.EscapeDataString(selectedModel.Id)}&duration={request.DurationSeconds}";

                using var req = new HttpRequestMessage(HttpMethod.Get, url);
                if (!string.IsNullOrEmpty(apiKey))
                {
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                }

                using var res = await client.SendAsync(req, cts.Token);
                job.ProgressPercent = 80;

                if (!res.IsSuccessStatusCode)
                {
                    job.Status = "failed";
                    job.ProgressPercent = 0;
                    job.ErrorMessage = res.StatusCode == HttpStatusCode.TooManyRequests
                        ? "Video provider rate limit (HTTP 429) reached. Please try again later or use our storyboard video maker."
                        : $"Video generation failed (HTTP {(int)res.StatusCode}). Try again later or use our storyboard video maker.";
                    return;
                }

                var contentType = res.Content.Headers.ContentType?.MediaType ?? "";
                if (contentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase))
                {
                    var bytes = await res.Content.ReadAsByteArrayAsync(cts.Token);
                    job.VideoDataUrl = $"data:{contentType};base64,{Convert.ToBase64String(bytes)}";
                    job.Status = "completed";
                    job.ProgressPercent = 100;
                }
                else
                {
                    job.Status = "failed";
                    job.ProgressPercent = 0;
                    job.ErrorMessage = "The video provider did not return a playable MP4 stream. Try our storyboard video maker.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Async video job {JobId} failed", jobId);
                job.Status = "failed";
                job.ProgressPercent = 0;
                job.ErrorMessage = "Video generation timed out or failed. Try again later or use our storyboard video maker.";
            }
        });

        return job;
    }

    public VideoJobStatus? GetJobStatus(string jobId)
        => VideoJobs.TryGetValue(jobId, out var job) ? job : null;

    private static string BuildImagePrompt(ImageRequest req)
    {
        var basePrompt = req.Prompt.Trim();
        if (!req.EnhancePrompt)
        {
            return $"{basePrompt}, {req.Style} style";
        }
        return $"{basePrompt}, {req.Style} style, well-composed, crisp details, balanced lighting";
    }

    private static (int width, int height) ParseDimensions(string aspectRatio, string resolution)
    {
        var baseSize = resolution switch
        {
            "512x512" => 512,
            "768x768" => 768,
            _ => 1024
        };

        return aspectRatio switch
        {
            "16:9" => (baseSize, Math.Max(256, (int)(baseSize * 9.0 / 16.0 / 8) * 8)),
            "9:16" => (Math.Max(256, (int)(baseSize * 9.0 / 16.0 / 8) * 8), baseSize),
            "4:3" => (baseSize, Math.Max(256, (int)(baseSize * 3.0 / 4.0 / 8) * 8)),
            _ => (baseSize, baseSize)
        };
    }

    private static List<AIModelInfo> ParseModelsJson(string json, string requestedModality)
    {
        var list = new List<AIModelInfo>();
        using var doc = JsonDocument.Parse(json);
        JsonElement rootArray = doc.RootElement;

        if (rootArray.ValueKind == JsonValueKind.Object && rootArray.TryGetProperty("data", out var dataProp) && dataProp.ValueKind == JsonValueKind.Array)
        {
            rootArray = dataProp;
        }

        if (rootArray.ValueKind != JsonValueKind.Array) return list;

        foreach (var el in rootArray.EnumerateArray())
        {
            var id = el.TryGetProperty("id", out var idEl) ? idEl.GetString()
                : el.TryGetProperty("name", out var nameEl) ? nameEl.GetString()
                : null;
            if (string.IsNullOrWhiteSpace(id)) continue;

            var modality = el.TryGetProperty("type", out var typeEl) ? typeEl.GetString()
                : el.TryGetProperty("category", out var catEl) ? catEl.GetString()
                : requestedModality;

            var paidOnly = el.TryGetProperty("paid_only", out var poEl) && poEl.ValueKind == JsonValueKind.True;
            var tier = el.TryGetProperty("tier", out var tierEl) ? tierEl.GetString() : null;
            var isFree = !paidOnly && (tier is null || !tier.Equals("paid", StringComparison.OrdinalIgnoreCase));

            var desc = el.TryGetProperty("description", out var descEl) ? descEl.GetString() ?? "" : "";

            list.Add(new AIModelInfo
            {
                Id = id,
                Name = el.TryGetProperty("name", out var nEl) ? nEl.GetString() ?? id : id,
                Modality = modality ?? requestedModality,
                Description = desc,
                IsFree = isFree,
                PaidOnly = paidOnly,
                PricingSummary = paidOnly ? "Paid / Pollen required" : "Free tier eligible"
            });
        }

        return list;
    }
}
