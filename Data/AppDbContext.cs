using FreeAIHub.Models;
using Microsoft.EntityFrameworkCore;

namespace FreeAIHub.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<BlogPostEntity> BlogPosts => Set<BlogPostEntity>();
    public DbSet<ToolConfigEntity> ToolConfigs => Set<ToolConfigEntity>();
    public DbSet<GenerationAuditEntity> GenerationAudits => Set<GenerationAuditEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<BlogPostEntity>()
            .HasIndex(b => b.Slug)
            .IsUnique();

        modelBuilder.Entity<ToolConfigEntity>()
            .HasIndex(t => t.Slug)
            .IsUnique();
    }
}
