using Microsoft.EntityFrameworkCore;
using Redir;

var builder = WebApplication.CreateBuilder(args);

// SQLite：預設放在 /app/data/redir.db（容器內），本地開發則用 ./data/redir.db
var dbPath = builder.Configuration["Database:Path"]
    ?? Path.Combine(AppContext.BaseDirectory, "data", "redir.db");
Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite($"Data Source={dbPath}"));

builder.WebHost.UseUrls("http://+:8080");

var app = builder.Build();

// 啟動時自動建表
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Healthcheck
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// 302 redirect：GET /r/{key}
app.MapGet("/r/{key}", async (string key, AppDbContext db) =>
{
    var entry = await db.Redirects.FindAsync(key);
    return entry is null
        ? Results.NotFound(new { error = "key not found", key })
        : Results.Redirect(entry.Url, permanent: false);
});

// 列出全部：GET /admin/redirects
app.MapGet("/admin/redirects", async (AppDbContext db) =>
    Results.Ok(await db.Redirects.AsNoTracking().ToListAsync()));

// 新增：POST /admin/redirects
app.MapPost("/admin/redirects", async (RedirectDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Key) || string.IsNullOrWhiteSpace(dto.Url))
        return Results.BadRequest(new { error = "key and url are required" });

    if (!Uri.TryCreate(dto.Url, UriKind.Absolute, out _))
        return Results.BadRequest(new { error = "url must be absolute" });

    if (await db.Redirects.AnyAsync(r => r.Key == dto.Key))
        return Results.Conflict(new { error = "key already exists", key = dto.Key });

    var entry = new Redirect { Key = dto.Key, Url = dto.Url, CreatedAt = DateTime.UtcNow };
    db.Redirects.Add(entry);
    await db.SaveChangesAsync();

    return Results.Created($"/admin/redirects/{entry.Key}", entry);
});

// 刪除：DELETE /admin/redirects/{key}
app.MapDelete("/admin/redirects/{key}", async (string key, AppDbContext db) =>
{
    var entry = await db.Redirects.FindAsync(key);
    if (entry is null) return Results.NotFound();

    db.Redirects.Remove(entry);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

public record RedirectDto(string Key, string Url);
