using System.ComponentModel.DataAnnotations;

namespace FreeAIHub.Models;

public class ScriptRequest
{
    [Required(ErrorMessage = "Please enter a script topic.")]
    [StringLength(300, MinimumLength = 3, ErrorMessage = "Topic must be between 3 and 300 characters.")]
    public string Topic { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = "YouTube videos";

    [StringLength(120)]
    public string TargetAudience { get; set; } = "General international audience";

    [Required]
    public string Language { get; set; } = "English";

    [Required]
    public string Duration { get; set; } = "5 minutes";

    [Required]
    public string Tone { get; set; } = "Engaging & Clear";

    [Range(1, 20, ErrorMessage = "Number of scenes must be between 1 and 20.")]
    public int SceneCount { get; set; } = 5;

    [StringLength(200)]
    public string? CharacterNames { get; set; }

    [StringLength(800)]
    public string? AdditionalInstructions { get; set; }

    public string? ModelId { get; set; }
}

public class ScriptGenerationResult
{
    public bool Success { get; set; }
    public string ModelUsed { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
}
