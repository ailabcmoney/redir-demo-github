using Microsoft.EntityFrameworkCore;

namespace Redir;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Redirect> Redirects => Set<Redirect>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Redirect>(e =>
        {
            e.HasKey(r => r.Key);
            e.Property(r => r.Key).HasMaxLength(64);
            e.Property(r => r.Url).IsRequired();
        });
    }
}

public class Redirect
{
    public string Key { get; set; } = "";
    public string Url { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
