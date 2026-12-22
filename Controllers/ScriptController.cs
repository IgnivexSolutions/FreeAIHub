using System.Text;
using FreeAIHub.Configuration;
using FreeAIHub.Data;
using FreeAIHub.Models;
using FreeAIHub.Services.AI;
using FreeAIHub.Services.SEO;
using FreeAIHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FreeAIHub.Controllers;

public class ScriptController : Controller
{
    private readonly IModelCatalogService _catalog;
    private readonly IAITextService _textService;
    private readonly IGenerationAuditRepository _audit;
    private readonly SiteOptions _site;

    public ScriptController(
        IModelCatalogService catalog,
        IAITextService textService,
        IGenerationAuditRepository audit,
        IOptions<SiteOptions> site)
    {
        _catalog = catalog;
        _textService = textService;
        _audit = audit;
        _site = site.Value;
    }

    [HttpGet("/ai-script-writer")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var baseUrl = _site.BaseUrl.TrimEnd('/');
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "AI Script Writer – Free YouTube, Shorts & Story Script Generator | FreeAIHub",
            Description = "Generate complete, scene-by-scene AI scripts with dialogue, visual cues, camera directions, and calls to action in English, Urdu, Roman Urdu, Arabic, and Hindi.",
            CanonicalUrl = $"{baseUrl}/ai-script-writer",
            Breadcrumbs = new() { ("Home", "/"), ("AI Script Writer", "/ai-script-writer") },
            JsonLdBlocks = new()
            {
                System.Text.Json.JsonSerializer.Serialize(new Dictionary<string, object> {
                    ["@context"] = "https://schema.org",
                    ["@type"] = "SoftwareApplication",
                    ["name"] = "FreeAIHub AI Script Writer",
                    ["applicationCategory"] = "MultimediaApplication",
                    ["operatingSystem"] = "Web",
                    ["offers"] = new Dictionary<string, object> { ["@type"] = "Offer", ["price"] = "0", ["priceCurrency"] = "USD" }
                })
            }
        };

        var models = await _catalog.GetModelsByModalityAsync("text", ct);
        return View(new ScriptPageViewModel { AvailableModels = models });
    }

    [HttpPost("/ai-script-writer/generate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate([FromBody] ScriptRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var err = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Invalid script request.";
            return BadRequest(new { success = false, error = err });
        }

        var systemPrompt = """
            You are an experienced video scriptwriter and director. Write a COMPLETE, production-ready script—never a short summary.
            Include all 9 sections clearly formatted with headings:
            1. Video Title
            2. Introduction / Hook
            3. Complete Spoken Script
            4. Scene-by-Scene Breakdown (for each scene include: Scene Number, Duration, Visual Description, Character Details, Dialogue, Camera Direction, Transition)
            5. Dialogue Summary
            6. Visual Descriptions & B-Roll Notes
            7. Suggested Background Music & Audio Mood
            8. Ending
            9. Call to Action
            """;

        var userPrompt = new StringBuilder()
            .AppendLine($"Topic: {request.Topic}")
            .AppendLine($"Video Category: {request.Category}")
            .AppendLine($"Target Audience: {request.TargetAudience}")
            .AppendLine($"Language: {request.Language}")
            .AppendLine($"Target Duration: {request.Duration}")
            .AppendLine($"Writing Tone: {request.Tone}")
            .AppendLine($"Number of Scenes: {request.SceneCount}")
            .AppendLine($"Character Names: {(string.IsNullOrWhiteSpace(request.CharacterNames) ? "Host / Narrator" : request.CharacterNames)}")
            .AppendLine($"Additional Instructions: {(string.IsNullOrWhiteSpace(request.AdditionalInstructions) ? "None" : request.AdditionalInstructions)}")
            .ToString();

        var userApiKey = Request.Headers["X-Pollinations-Key"].FirstOrDefault();
        var result = await _textService.GenerateTextAsync(systemPrompt, userPrompt, request.ModelId, userApiKey, ct);

        await _audit.LogAsync(new GenerationAuditEntity
        {
            Modality = "text",
            ToolSlug = "ai-script-writer",
            ModelUsed = result.ModelUsed,
            Succeeded = result.Success,
            ErrorSummary = result.ErrorMessage?[..Math.Min(280, result.ErrorMessage.Length)]
        }, ct);

        if (!result.Success)
        {
            return Ok(new { success = false, modelUsed = result.ModelUsed, error = result.ErrorMessage });
        }

        return Ok(new { success = true, modelUsed = result.ModelUsed, content = result.Content });
    }

    [HttpGet("/api/models/{modality}")]
    public async Task<IActionResult> GetModels(string modality, CancellationToken ct)
    {
        if (modality is not ("text" or "image" or "video"))
        {
            return BadRequest(new { error = "Invalid modality." });
        }
        var models = await _catalog.GetModelsByModalityAsync(modality, ct);
        return Ok(models);
    }
}
