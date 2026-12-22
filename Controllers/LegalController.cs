using System.ComponentModel.DataAnnotations;
using FreeAIHub.Configuration;
using FreeAIHub.Services.SEO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FreeAIHub.Controllers;

public class LegalController : Controller
{
    private readonly SiteOptions _site;

    public LegalController(IOptions<SiteOptions> site)
    {
        _site = site.Value;
    }

    [HttpGet("/about")]
    public IActionResult About()
    {
        var baseUrl = _site.BaseUrl.TrimEnd('/');
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "About FreeAIHub – Free International AI Creative Platform",
            Description = "Learn how FreeAIHub delivers free AI script writing, image generation, and video tools using transparent API integrations.",
            CanonicalUrl = $"{baseUrl}/about",
            Breadcrumbs = new() { ("Home", "/"), ("About Us", "/about") }
        };
        return View();
    }

    [HttpGet("/contact")]
    public IActionResult Contact()
    {
        var baseUrl = _site.BaseUrl.TrimEnd('/');
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "Contact Us | FreeAIHub",
            Description = "Send feedback, bug reports, or partnership inquiries to FreeAIHub.",
            CanonicalUrl = $"{baseUrl}/contact",
            Breadcrumbs = new() { ("Home", "/"), ("Contact Us", "/contact") }
        };
        return View(new ContactFormModel());
    }

    [HttpPost("/contact")]
    [ValidateAntiForgeryToken]
    public IActionResult Contact(ContactFormModel model)
    {
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "Contact Us | FreeAIHub",
            Description = "Send feedback, bug reports, or partnership inquiries to FreeAIHub.",
            CanonicalUrl = $"{_site.BaseUrl.TrimEnd('/')}/contact"
        };

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        ViewBag.Submitted = true;
        return View(model);
    }

    [HttpGet("/privacy-policy")]
    public IActionResult Privacy()
    {
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "Privacy Policy | FreeAIHub",
            Description = "How FreeAIHub handles prompts, external AI provider requests (Pollinations), API keys, and future AdSense cookies.",
            CanonicalUrl = $"{_site.BaseUrl.TrimEnd('/')}/privacy-policy"
        };
        return View();
    }

    [HttpGet("/terms")]
    public IActionResult Terms()
    {
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "Terms of Service | FreeAIHub",
            Description = "Terms of service for using FreeAIHub's AI script, image, video, and productivity tools.",
            CanonicalUrl = $"{_site.BaseUrl.TrimEnd('/')}/terms"
        };
        return View();
    }

    [HttpGet("/disclaimer")]
    public IActionResult Disclaimer()
    {
        ViewData["Seo"] = new SeoMetadata
        {
            Title = "Disclaimer | FreeAIHub",
            Description = "Transparency disclaimer covering AI-generated outputs, third-party model availability, and storyboard video rendering.",
            CanonicalUrl = $"{_site.BaseUrl.TrimEnd('/')}/disclaimer"
        };
        return View();
    }

    [HttpGet("/health")]
    public IActionResult Health()
        => Ok(new { status = "healthy", service = "FreeAIHub", timestampUtc = DateTimeOffset.UtcNow });
}

public class ContactFormModel
{
    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a valid email address.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your message.")]
    [StringLength(2000, MinimumLength = 10)]
    public string Message { get; set; } = string.Empty;
}
