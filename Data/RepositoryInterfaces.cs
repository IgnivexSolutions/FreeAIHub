using FreeAIHub.Models;
using Microsoft.EntityFrameworkCore;

namespace FreeAIHub.Data;

public interface IBlogRepository
{
    Task<List<BlogPostEntity>> GetAllAsync(CancellationToken ct = default);
    Task<BlogPostEntity?> GetBySlugAsync(string slug, CancellationToken ct = default);
}

public interface IGenerationAuditRepository
{
    Task LogAsync(GenerationAuditEntity entry, CancellationToken ct = default);
}

public class EfBlogRepository : IBlogRepository
{
    private readonly AppDbContext _db;

    public EfBlogRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<BlogPostEntity>> GetAllAsync(CancellationToken ct = default)
        => _db.BlogPosts.AsNoTracking().OrderByDescending(p => p.PublishedAtUtc).ToListAsync(ct);

    public Task<BlogPostEntity?> GetBySlugAsync(string slug, CancellationToken ct = default)
        => _db.BlogPosts.AsNoTracking().FirstOrDefaultAsync(p => p.Slug == slug, ct);
}

public class EfGenerationAuditRepository : IGenerationAuditRepository
{
    private readonly AppDbContext _db;

    public EfGenerationAuditRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task LogAsync(GenerationAuditEntity entry, CancellationToken ct = default)
    {
        _db.GenerationAudits.Add(entry);
        await _db.SaveChangesAsync(ct);
    }
}
