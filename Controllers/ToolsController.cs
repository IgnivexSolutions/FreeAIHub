using System.ComponentModel.DataAnnotations;
using FreeAIHub.Configuration;
using FreeAIHub.Data;
using FreeAIHub.Models;
using FreeAIHub.Services.AI;
using FreeAIHub.Services.SEO;
using FreeAIHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FreeAIHub.Controllers;

public class ToolsController : Controller
{
    private readonly IModelCatalogService _catalog;
    private readonly IAITextService _textService;
    private readonly IGenerationAuditRepository _audit;
    private readonly SiteOptions _site;

    public ToolsController(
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

    [HttpGet("/ai-tools")]
    public IActionResult Index([FromQuery] string? q, [FromQuery] string? category)
    {
        var baseUrl = _site.BaseUrl.TrimEnd('/');
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "All AI Tools – Free Script, Image, Video & Writing Utilities | FreeAIHub",
            Description = "Explore all free AI-powered tools on FreeAIHub including script writing, image generation, video creation, YouTube SEO, social captions, resumes, and emails.",
            CanonicalUrl = $"{baseUrl}/ai-tools",
            Breadcrumbs = new() { ("Home", "/"), ("All AI Tools", "/ai-tools") }
        };

        var tools = AIToolCatalog.AdditionalTools.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(category))
        {
            tools = tools.Where(t => t.Category.Equals(category.Trim(), StringComparison.OrdinalIgnoreCase));
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            tools = tools.Where(t =>
                t.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.ShortDescription.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.Category.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return View(new AllToolsViewModel
        {
            Query = q,
            Category = category,
            AdditionalTools = tools.ToList()
        });
    }

    [HttpGet("/ai-youtube-title-generator")]
    [HttpGet("/ai-youtube-description-generator")]
    [HttpGet("/ai-youtube-script-outline")]
    [HttpGet("/ai-instagram-caption-generator")]
    [HttpGet("/ai-hashtag-generator")]
    [HttpGet("/ai-email-writer")]
    [HttpGet("/ai-resume-generator")]
    [HttpGet("/ai-cover-letter-generator")]
    [HttpGet("/ai-story-generator")]
    [HttpGet("/ai-image-prompt-enhancer")]
    [HttpGet("/ai-video-prompt-enhancer")]
    [HttpGet("/ai-blog-outline-generator")]
    public async Task<IActionResult> Detail(CancellationToken ct)
    {
        var slug = HttpContext.Request.Path.Value?.Trim('/') ?? string.Empty;
        var tool = AIToolCatalog.GetBySlug(slug);
        if (tool is null) return NotFound();

        var baseUrl = _site.BaseUrl.TrimEnd('/');
        ViewData["Seo"] = new SeoMetadata
        {
            Title = $"{tool.Name} – Free Online AI Tool | FreeAIHub",
            Description = tool.ShortDescription,
            CanonicalUrl = $"{baseUrl}{tool.Route}",
            Breadcrumbs = new() { ("Home", "/"), ("All AI Tools", "/ai-tools"), (tool.Name, tool.Route) },
            JsonLdBlocks = new()
            {
                System.Text.Json.JsonSerializer.Serialize(new Dictionary<string, object> {
                    ["@context"] = "https://schema.org",
                    ["@type"] = "SoftwareApplication",
                    ["name"] = tool.Name,
                    ["applicationCategory"] = "UtilitiesApplication",
                    ["operatingSystem"] = "Web",
                    ["offers"] = new Dictionary<string, object> { ["@type"] = "Offer", ["price"] = "0", ["priceCurrency"] = "USD" }
                })
            }
        };

        var models = await _catalog.GetModelsByModalityAsync("text", ct);
        var related = AIToolCatalog.AdditionalTools.Where(t => t.Slug != tool.Slug).Take(4).ToList();

        return View(new GenericToolViewModel
        {
            Tool = tool,
            AvailableModels = models,
            RelatedTools = related
        });
    }

    [HttpPost("/ai-tools/generate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate([FromBody] GenericToolRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var err = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Invalid input.";
            return BadRequest(new { success = false, error = err });
        }

        var tool = AIToolCatalog.GetBySlug(request.ToolSlug);
        if (tool is null)
        {
            return NotFound(new { success = false, error = "Tool not found." });
        }

        var userPrompt = $"{tool.PrimaryInputLabel}: {request.PrimaryInput.Trim()}\n{tool.SecondaryInputLabel}: {(string.IsNullOrWhiteSpace(request.SecondaryInput) ? "Default" : request.SecondaryInput.Trim())}";
        var userApiKey = Request.Headers["X-Pollinations-Key"].FirstOrDefault();

        var result = await _textService.GenerateTextAsync(tool.SystemPrompt, userPrompt, request.ModelId, userApiKey, ct);

        await _audit.LogAsync(new GenerationAuditEntity
        {
            Modality = "text",
            ToolSlug = tool.Slug,
            ModelUsed = result.ModelUsed,
            Succeeded = result.Success,
            ErrorSummary = result.ErrorMessage?[..Math.Min(280, result.ErrorMessage.Length)]
        }, ct);

        return Ok(new
        {
            success = result.Success,
            modelUsed = result.ModelUsed,
            content = result.Content,
            error = result.ErrorMessage
        });
    }
}

public class GenericToolRequest
{
    [Required]
    public string ToolSlug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your topic or input.")]
    [StringLength(1500, MinimumLength = 3)]
    public string PrimaryInput { get; set; } = string.Empty;

    [StringLength(400)]
    public string? SecondaryInput { get; set; }

    public string? ModelId { get; set; }
}
