namespace FreeAIHub.Models;

public class AIModelInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Modality { get; set; } = "text"; // text, image, video, audio
    public string Description { get; set; } = string.Empty;
    public bool IsFree { get; set; }
    public bool PaidOnly { get; set; }
    public string? PricingSummary { get; set; }
    public List<string> Capabilities { get; set; } = new();
    public int? MaxDurationSeconds { get; set; }
    public List<string> SupportedAspectRatios { get; set; } = new();
}
