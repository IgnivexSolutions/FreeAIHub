using FreeAIHub.Configuration;
using FreeAIHub.Data;
using FreeAIHub.Middleware;
using FreeAIHub.Services.AI;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var dpKeysPath = Path.Combine(builder.Environment.ContentRootPath, "Data", "dpkeys");
Directory.CreateDirectory(dpKeysPath);
builder.Services.AddDataProtection()
    .SetApplicationName("FreeAIHub")
    .PersistKeysToFileSystem(new DirectoryInfo(dpKeysPath));

builder.Services.Configure<PollinationsOptions>(builder.Configuration.GetSection(PollinationsOptions.SectionName));
builder.Services.Configure<ExternalAIOptions>(builder.Configuration.GetSection(ExternalAIOptions.SectionName));
builder.Services.Configure<RateLimitingOptions>(builder.Configuration.GetSection(RateLimitingOptions.SectionName));
builder.Services.Configure<AdSenseOptions>(builder.Configuration.GetSection(AdSenseOptions.SectionName));
builder.Services.Configure<SiteOptions>(builder.Configuration.GetSection(SiteOptions.SectionName));

builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

var timeoutSec = builder.Configuration.GetValue<int>("Pollinations:RequestTimeoutSeconds", 90);
builder.Services.AddHttpClient("Pollinations", client =>
{
    client.Timeout = TimeSpan.FromSeconds(Math.Max(15, timeoutSec));
    client.DefaultRequestHeaders.UserAgent.ParseAdd("FreeAIHub/2.0 (+https://freeaihub.onrender.com)");
});

var connStr = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=freeaihub.db";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connStr));

builder.Services.AddScoped<IBlogRepository, EfBlogRepository>();
builder.Services.AddScoped<IGenerationAuditRepository, EfGenerationAuditRepository>();

builder.Services.AddScoped<PollinationsAIService>();
builder.Services.AddScoped<IModelCatalogService>(sp => sp.GetRequiredService<PollinationsAIService>());
builder.Services.AddScoped<IAITextService, MultiProviderTextService>();
builder.Services.AddScoped<IAIImageService>(sp => sp.GetRequiredService<PollinationsAIService>());
builder.Services.AddScoped<IAIVideoService>(sp => sp.GetRequiredService<PollinationsAIService>());

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    SeedData.Initialize(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseResponseCompression();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<RateLimitingMiddleware>();

app.UseStaticFiles();
app.UseRouting();

app.MapControllers();

app.Run();
