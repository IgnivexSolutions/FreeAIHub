using System.Text;
using FreeAIHub.Configuration;
using FreeAIHub.Data;
using FreeAIHub.Services.AI;
using FreeAIHub.Services.SEO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FreeAIHub.Controllers;

public class SitemapController : Controller
{
    private readonly IBlogRepository _blogRepo;
    private readonly SiteOptions _site;

    public SitemapController(IBlogRepository blogRepo, IOptions<SiteOptions> site)
    {
        _blogRepo = blogRepo;
        _site = site.Value;
    }

    [HttpGet("/sitemap.xml")]
    [Produces("application/xml")]
    public async Task<IActionResult> Xml(CancellationToken ct)
    {
        var baseUrl = _site.BaseUrl.TrimEnd('/');
        var routes = new List<string>
        {
            "/",
            "/ai-script-writer",
            "/ai-image-generator",
            "/ai-video-generator",
            "/ai-tools",
            "/blog",
            "/about",
            "/contact",
            "/privacy-policy",
            "/terms",
            "/disclaimer",
            "/sitemap"
        };

        routes.AddRange(AIToolCatalog.AdditionalTools.Select(t => t.Route));

        var posts = await _blogRepo.GetAllAsync(ct);
        routes.AddRange(posts.Select(p => $"/blog/{p.Slug}"));

        var sb = new StringBuilder();
        sb.AppendLine("""<?xml version="1.0" encoding="UTF-8"?>""");
        sb.AppendLine("""<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">""");
        foreach (var route in routes.Distinct())
        {
            sb.AppendLine($"  <url><loc>{baseUrl}{route}</loc><changefreq>weekly</changefreq></url>");
        }
        sb.AppendLine("</urlset>");

        return Content(sb.ToString(), "application/xml", Encoding.UTF8);
    }

    [HttpGet("/robots.txt")]
    [Produces("text/plain")]
    public IActionResult Robots()
    {
        var baseUrl = _site.BaseUrl.TrimEnd('/');
        var content = $"User-agent: *\nAllow: /\n\nSitemap: {baseUrl}/sitemap.xml\n";
        return Content(content, "text/plain", Encoding.UTF8);
    }

    [HttpGet("/sitemap")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var baseUrl = _site.BaseUrl.TrimEnd('/');
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "HTML Sitemap | FreeAIHub",
            Description = "Browse all FreeAIHub AI tools, blog guides, and legal pages.",
            CanonicalUrl = $"{baseUrl}/sitemap",
            Breadcrumbs = new() { ("Home", "/"), ("Sitemap", "/sitemap") }
        };

        var posts = await _blogRepo.GetAllAsync(ct);
        return View(posts);
    }
}
