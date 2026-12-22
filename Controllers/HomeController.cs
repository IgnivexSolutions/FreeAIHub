using System.Diagnostics;
using FreeAIHub.Configuration;
using FreeAIHub.Data;
using FreeAIHub.Models;
using FreeAIHub.Services.AI;
using FreeAIHub.Services.SEO;
using FreeAIHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FreeAIHub.Controllers;

public class HomeController : Controller
{
    private readonly IBlogRepository _blogRepo;
    private readonly SiteOptions _site;

    public HomeController(IBlogRepository blogRepo, IOptions<SiteOptions> site)
    {
        _blogRepo = blogRepo;
        _site = site.Value;
    }

    [HttpGet("/")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var baseUrl = _site.BaseUrl.TrimEnd('/');
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "FreeAIHub – Create. Imagine. Generate. All with AI.",
            Description = "Write powerful scripts, generate stunning images and create amazing videos using FreeAIHub's free AI-powered creative tools.",
            CanonicalUrl = $"{baseUrl}/",
            JsonLdBlocks = new()
            {
                $$"""{"@context":"https://schema.org","@type":"WebSite","name":"FreeAIHub","url":"{{baseUrl}}/"}"""
            }
        };

        var posts = await _blogRepo.GetAllAsync(ct);
        var vm = new HomeViewModel
        {
            PopularTools = AIToolCatalog.AdditionalTools.Where(t => t.IsPopular).Take(6).ToList(),
            RecentlyAddedTools = AIToolCatalog.AdditionalTools.Where(t => t.IsRecentlyAdded).Take(4).ToList(),
            RecentPosts = posts.Take(3).ToList()
        };

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpGet("/error")]
    public IActionResult Error()
    {
        return View("~/Views/Shared/Error.cshtml", new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            Message = "An unexpected error occurred while processing your request."
        });
    }
}
