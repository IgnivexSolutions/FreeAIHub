using FreeAIHub.Models;

namespace FreeAIHub.Services.AI;

public interface IModelCatalogService
{
    Task<List<AIModelInfo>> GetModelsByModalityAsync(string modality, CancellationToken ct = default);
    Task<AIModelInfo?> SelectBestFreeModelAsync(string modality, string? requestedModelId = null, bool allowPaidWithByop = false, CancellationToken ct = default);
}

public interface IAITextService
{
    Task<ScriptGenerationResult> GenerateTextAsync(
        string systemPrompt,
        string userPrompt,
        string? requestedModelId = null,
        string? userApiKey = null,
        CancellationToken ct = default);
}

public interface IAIImageService
{
    Task<ImageGenerationResult> GenerateImagesAsync(
        ImageRequest request,
        string? userApiKey = null,
        CancellationToken ct = default);
}

public interface IAIVideoService
{
    Task<VideoJobStatus> StartVideoJobAsync(
        VideoRequest request,
        string? userApiKey = null,
        CancellationToken ct = default);

    VideoJobStatus? GetJobStatus(string jobId);
}
