using System.ComponentModel.DataAnnotations;

namespace FreeAIHub.Models;

public class BlogPostEntity
{
    public int Id { get; set; }

    [Required, MaxLength(180)]
    public string Slug { get; set; } = string.Empty;

    [Required, MaxLength(220)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string Excerpt { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Category { get; set; } = string.Empty;

    [Required]
    public string ContentHtml { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Author { get; set; } = "FreeAIHub Editorial";

    [MaxLength(40)]
    public string ReadTime { get; set; } = "5 min read";

    public DateTime PublishedAtUtc { get; set; } = DateTime.UtcNow;

    public string RelatedToolRoutesJson { get; set; } = "[]";
}

public class ToolConfigEntity
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Slug { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Category { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string ShortDescription { get; set; } = string.Empty;

    public bool IsPopular { get; set; }
    public bool IsRecentlyAdded { get; set; }
    public bool IsEnabled { get; set; } = true;
}

public class GenerationAuditEntity
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string Modality { get; set; } = string.Empty; // text, image, video

    [MaxLength(120)]
    public string ToolSlug { get; set; } = string.Empty;

    [MaxLength(140)]
    public string ModelUsed { get; set; } = string.Empty;

    public bool Succeeded { get; set; }

    [MaxLength(300)]
    public string? ErrorSummary { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
