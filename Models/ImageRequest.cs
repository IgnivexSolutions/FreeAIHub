using System.ComponentModel.DataAnnotations;

namespace FreeAIHub.Models;

public class ImageRequest
{
    [Required(ErrorMessage = "Please enter an image prompt.")]
    [StringLength(1000, MinimumLength = 3, ErrorMessage = "Prompt must be between 3 and 1000 characters.")]
    public string Prompt { get; set; } = string.Empty;

    [StringLength(400)]
    public string? NegativePrompt { get; set; }

    [Required]
    public string Style { get; set; } = "Photorealistic";

    [Required]
    public string AspectRatio { get; set; } = "1:1";

    [Required]
    public string Resolution { get; set; } = "1024x1024";

    [Range(1, 4, ErrorMessage = "You can generate between 1 and 4 images per request.")]
    public int Count { get; set; } = 1;

    public bool EnhancePrompt { get; set; } = true;

    public string? ModelId { get; set; }
}

public class ImageGenerationResult
{
    public bool Success { get; set; }
    public string ModelUsed { get; set; } = string.Empty;
    public string EnhancedPromptUsed { get; set; } = string.Empty;
    public List<string> ImageDataUrls { get; set; } = new();
    public string? LimitationsNote { get; set; }
    public string? ErrorMessage { get; set; }
}
