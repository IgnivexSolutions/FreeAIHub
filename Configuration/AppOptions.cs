namespace FreeAIHub.Configuration;

public class PollinationsOptions
{
    public const string SectionName = "Pollinations";
    public string BaseUrl { get; set; } = "https://gen.pollinations.ai";
    public string FallbackTextBaseUrl { get; set; } = "https://text.pollinations.ai";
    public string FallbackImageBaseUrl { get; set; } = "https://image.pollinations.ai";
    public string ApiKey { get; set; } = string.Empty;
    public string DefaultTextModel { get; set; } = string.Empty;
    public string DefaultImageModel { get; set; } = string.Empty;
    public string DefaultVideoModel { get; set; } = string.Empty;
    public int RequestTimeoutSeconds { get; set; } = 90;
    public int ModelCacheMinutes { get; set; } = 15;
}

public class ExternalAIOptions
{
    public const string SectionName = "ExternalAI";
    public string Provider { get; set; } = "pollinations"; // pollinations, openai, groq, openrouter, gemini
    public string ApiKey { get; set; } = string.Empty;
    public string DefaultModel { get; set; } = string.Empty;
}

public class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";
    public int MaxRequestsPerMinutePerIp { get; set; } = 30;
    public int MaxAiGenerationsPerHourPerIp { get; set; } = 25;
}

public class AdSenseOptions
{
    public const string SectionName = "AdSense";
    public bool Enabled { get; set; } = false;
    public string PublisherId { get; set; } = string.Empty;
}

public class SiteOptions
{
    public const string SectionName = "Site";
    public string BaseUrl { get; set; } = "https://freeaihub.onrender.com";
    public string BrandName { get; set; } = "FreeAIHub";
    public string Tagline { get; set; } = "Create. Imagine. Generate. All with AI.";
}
