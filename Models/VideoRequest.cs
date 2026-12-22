using System.ComponentModel.DataAnnotations;

namespace FreeAIHub.Models;

public class VideoRequest
{
    [Required(ErrorMessage = "Please enter a video prompt.")]
    [StringLength(800, MinimumLength = 3, ErrorMessage = "Prompt must be between 3 and 800 characters.")]
    public string Prompt { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ImageReferenceUrl { get; set; }

    [Required]
    public string Style { get; set; } = "Cinematic";

    [Required]
    public string AspectRatio { get; set; } = "16:9";

    [Range(2, 15)]
    public int DurationSeconds { get; set; } = 5;

    [Required]
    public string Resolution { get; set; } = "720p";

    public string? ModelId { get; set; }
}

public class VideoJobStatus
{
    public string JobId { get; set; } = string.Empty;
    public string Status { get; set; } = "queued"; // queued, processing, completed, failed, unavailable
    public int ProgressPercent { get; set; }
    public string ModelUsed { get; set; } = string.Empty;
    public string? VideoDataUrl { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
