using FreeAIHub.Configuration;
using FreeAIHub.Data;
using FreeAIHub.Models;
using FreeAIHub.Services.AI;
using FreeAIHub.Services.SEO;
using FreeAIHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FreeAIHub.Controllers;

public class VideoController : Controller
{
    private readonly IModelCatalogService _catalog;
    private readonly IAIVideoService _videoService;
    private readonly IAITextService _textService;
    private readonly IGenerationAuditRepository _audit;
    private readonly SiteOptions _site;

    public VideoController(
        IModelCatalogService catalog,
        IAIVideoService videoService,
        IAITextService textService,
        IGenerationAuditRepository audit,
        IOptions<SiteOptions> site)
    {
        _catalog = catalog;
        _videoService = videoService;
        _textService = textService;
        _audit = audit;
        _site = site.Value;
    }

    [HttpGet("/ai-video-generator")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var baseUrl = _site.BaseUrl.TrimEnd('/');
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "AI Video Generator & Storyboard Video Maker | FreeAIHub",
            Description = "Generate AI videos when free models are available, or build narrated slideshow videos with scenes, captions, and transitions using our browser Storyboard Video Maker.",
            CanonicalUrl = $"{baseUrl}/ai-video-generator",
            Breadcrumbs = new() { ("Home", "/"), ("AI Video Generator", "/ai-video-generator") },
            JsonLdBlocks = new()
            {
                System.Text.Json.JsonSerializer.Serialize(new Dictionary<string, object> {
                    ["@context"] = "https://schema.org",
                    ["@type"] = "SoftwareApplication",
                    ["name"] = "FreeAIHub AI Video Generator",
                    ["applicationCategory"] = "MultimediaApplication",
                    ["operatingSystem"] = "Web",
                    ["offers"] = new Dictionary<string, object> { ["@type"] = "Offer", ["price"] = "0", ["priceCurrency"] = "USD" }
                })
            }
        };

        var models = await _catalog.GetModelsByModalityAsync("video", ct);
        var hasFree = models.Any(m => m.IsFree && !m.PaidOnly);

        return View(new VideoPageViewModel
        {
            AvailableModels = models,
            HasFreeVideoModel = hasFree
        });
    }

    [HttpPost("/api/video/generate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate([FromBody] VideoRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var err = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Invalid video request.";
            return BadRequest(new { success = false, error = err });
        }

        var userApiKey = Request.Headers["X-Pollinations-Key"].FirstOrDefault();
        var job = await _videoService.StartVideoJobAsync(request, userApiKey, ct);

        await _audit.LogAsync(new GenerationAuditEntity
        {
            Modality = "video",
            ToolSlug = "ai-video-generator",
            ModelUsed = job.ModelUsed,
            Succeeded = job.Status != "unavailable" && job.Status != "failed",
            ErrorSummary = job.ErrorMessage?[..Math.Min(280, job.ErrorMessage.Length)]
        }, ct);

        return Ok(job);
    }

    [HttpGet("/api/video/status/{jobId}")]
    public IActionResult Status(string jobId)
    {
        var job = _videoService.GetJobStatus(jobId);
        if (job is null)
        {
            return NotFound(new { status = "not_found", errorMessage = "Video job not found or expired." });
        }
        return Ok(job);
    }

    [HttpPost("/api/video/storyboard-script")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateStoryboardScenes([FromBody] StoryboardRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Topic) || req.Topic.Trim().Length < 3)
        {
            return BadRequest(new { success = false, error = "Please enter a topic for your storyboard." });
        }

        var sceneCount = Math.Clamp(req.SceneCount, 2, 8);
        var systemPrompt = $$"""
            You are a storyboard planner. Return ONLY a valid JSON array with exactly {{sceneCount}} objects.
            Each object must have: "title" (short), "caption" (1 concise sentence for on-screen text), and "imagePrompt" (vivid visual description).
            Do not include markdown code fences or extra text outside the JSON array.
            """;

        var userApiKey = Request.Headers["X-Pollinations-Key"].FirstOrDefault();
        var res = await _textService.GenerateTextAsync(systemPrompt, $"Topic: {req.Topic.Trim()}. Style: {req.Style}.", null, userApiKey, ct);

        if (!res.Success)
        {
            return Ok(new { success = false, error = res.ErrorMessage });
        }

        return Ok(new { success = true, modelUsed = res.ModelUsed, rawJson = res.Content });
    }
}

public class StoryboardRequest
{
    public string Topic { get; set; } = string.Empty;
    public string Style { get; set; } = "Cinematic";
    public int SceneCount { get; set; } = 4;
}
