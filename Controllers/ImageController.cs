using FreeAIHub.Configuration;
using FreeAIHub.Data;
using FreeAIHub.Models;
using FreeAIHub.Services.AI;
using FreeAIHub.Services.SEO;
using FreeAIHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FreeAIHub.Controllers;

public class ImageController : Controller
{
    private readonly IModelCatalogService _catalog;
    private readonly IAIImageService _imageService;
    private readonly IGenerationAuditRepository _audit;
    private readonly SiteOptions _site;

    public ImageController(
        IModelCatalogService catalog,
        IAIImageService imageService,
        IGenerationAuditRepository audit,
        IOptions<SiteOptions> site)
    {
        _catalog = catalog;
        _imageService = imageService;
        _audit = audit;
        _site = site.Value;
    }

    [HttpGet("/ai-image-generator")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var baseUrl = _site.BaseUrl.TrimEnd('/');
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "AI Image Generator – Free Text-to-Image Creator | FreeAIHub",
            Description = "Generate photorealistic, cinematic, anime, 3D, and illustration artwork from text prompts using FreeAIHub's AI Image Generator.",
            CanonicalUrl = $"{baseUrl}/ai-image-generator",
            Breadcrumbs = new() { ("Home", "/"), ("AI Image Generator", "/ai-image-generator") },
            JsonLdBlocks = new()
            {
                System.Text.Json.JsonSerializer.Serialize(new Dictionary<string, object> {
                    ["@context"] = "https://schema.org",
                    ["@type"] = "SoftwareApplication",
                    ["name"] = "FreeAIHub AI Image Generator",
                    ["applicationCategory"] = "DesignApplication",
                    ["operatingSystem"] = "Web",
                    ["offers"] = new Dictionary<string, object> { ["@type"] = "Offer", ["price"] = "0", ["priceCurrency"] = "USD" }
                })
            }
        };

        var models = await _catalog.GetModelsByModalityAsync("image", ct);
        return View(new ImagePageViewModel { AvailableModels = models });
    }

    [HttpPost("/ai-image-generator/generate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate([FromBody] ImageRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var err = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Invalid image request.";
            return BadRequest(new { success = false, error = err });
        }

        var userApiKey = Request.Headers["X-Pollinations-Key"].FirstOrDefault();
        var result = await _imageService.GenerateImagesAsync(request, userApiKey, ct);

        await _audit.LogAsync(new GenerationAuditEntity
        {
            Modality = "image",
            ToolSlug = "ai-image-generator",
            ModelUsed = result.ModelUsed,
            Succeeded = result.Success,
            ErrorSummary = result.ErrorMessage?[..Math.Min(280, result.ErrorMessage.Length)]
        }, ct);

        return Ok(new
        {
            success = result.Success,
            modelUsed = result.ModelUsed,
            enhancedPrompt = result.EnhancedPromptUsed,
            images = result.ImageDataUrls,
            limitationsNote = result.LimitationsNote,
            error = result.ErrorMessage
        });
    }
}
