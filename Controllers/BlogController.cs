using FreeAIHub.Configuration;
using FreeAIHub.Data;
using FreeAIHub.Services.SEO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FreeAIHub.Controllers;

public class BlogController : Controller
{
    private readonly IBlogRepository _repo;
    private readonly SiteOptions _site;

    public BlogController(IBlogRepository repo, IOptions<SiteOptions> site)
    {
        _repo = repo;
        _site = site.Value;
    }

    [HttpGet("/blog")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var baseUrl = _site.BaseUrl.TrimEnd('/');
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "AI & Content Creation Blog | FreeAIHub",
            Description = "Practical guides on AI script writing, text-to-image prompting, storyboard video creation, and everyday creator workflows.",
            CanonicalUrl = $"{baseUrl}/blog",
            Breadcrumbs = new() { ("Home", "/"), ("Blog", "/blog") }
        };

        var posts = await _repo.GetAllAsync(ct);
        return View(posts);
    }

    [HttpGet("/blog/{slug}")]
    public async Task<IActionResult> Detail(string slug, CancellationToken ct)
    {
        var post = await _repo.GetBySlugAsync(slug, ct);
        if (post is null) return NotFound();

        var baseUrl = _site.BaseUrl.TrimEnd('/');
        ViewData["Seo"] = new SeoMetadata
        {
            Title = $"{post.Title} | FreeAIHub Blog",
            Description = post.Excerpt,
            CanonicalUrl = $"{baseUrl}/blog/{post.Slug}",
            OgType = "article",
            Breadcrumbs = new() { ("Home", "/"), ("Blog", "/blog"), (post.Title, $"/blog/{post.Slug}") }
        };

        return View(post);
    }
}
