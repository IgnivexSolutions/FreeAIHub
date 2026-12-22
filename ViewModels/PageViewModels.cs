using FreeAIHub.Models;
using FreeAIHub.Services.AI;

namespace FreeAIHub.ViewModels;

public class HomeViewModel
{
    public List<AIToolDefinition> PopularTools { get; set; } = new();
    public List<AIToolDefinition> RecentlyAddedTools { get; set; } = new();
    public List<BlogPostEntity> RecentPosts { get; set; } = new();
}

public class ScriptPageViewModel
{
    public ScriptRequest Request { get; set; } = new();
    public List<AIModelInfo> AvailableModels { get; set; } = new();
}

public class ImagePageViewModel
{
    public ImageRequest Request { get; set; } = new();
    public List<AIModelInfo> AvailableModels { get; set; } = new();
}

public class VideoPageViewModel
{
    public VideoRequest Request { get; set; } = new();
    public List<AIModelInfo> AvailableModels { get; set; } = new();
    public bool HasFreeVideoModel { get; set; }
}

public class AllToolsViewModel
{
    public string? Query { get; set; }
    public string? Category { get; set; }
    public List<AIToolDefinition> AdditionalTools { get; set; } = new();
}

public class GenericToolViewModel
{
    public AIToolDefinition Tool { get; set; } = new();
    public List<AIModelInfo> AvailableModels { get; set; } = new();
    public List<AIToolDefinition> RelatedTools { get; set; } = new();
}
