using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PastaPilot.Domain;

namespace PastaPilot.Infrastructure;

public sealed class ClipboardDbContext(DbContextOptions<ClipboardDbContext> options) : DbContext(options)
{
    public DbSet<ClipboardItem> ClipboardItems => Set<ClipboardItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClipboardItem>(e => 
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasConversion(
                v => v.Value, v => new ItemId(v));
            e.Property(x => x.Tags)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<string[]>(v, (JsonSerializerOptions?)null) ?? Array.Empty<string>())
                .HasColumnType("TEXT");
            e.Property(x => x.Image).HasColumnType("BLOB");
            e.HasIndex(x => x.Utc);
            e.HasIndex(x => x.Kind);
            e.HasIndex(x => x.Hash).IsUnique();
            e.ToTable("ClipboardItems");
        });
    }
}
