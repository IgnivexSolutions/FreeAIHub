namespace FreeAIHub.Services.SEO;

public class SeoMetadata
{
    public string Title { get; set; } = "FreeAIHub – Create. Imagine. Generate. All with AI.";
    public string Description { get; set; } = "Write powerful scripts, generate stunning images, and create videos using FreeAIHub's free AI-powered creative tools.";
    public string CanonicalUrl { get; set; } = string.Empty;
    public string OgType { get; set; } = "website";
    public List<string> JsonLdBlocks { get; set; } = new();
    public List<(string Label, string Url)> Breadcrumbs { get; set; } = new();
}
