using GamersCommunity.Core.Outbox;
using GamersCommunity.Core.Platform;
using Microsoft.EntityFrameworkCore;
using Template.Database.Models;

namespace Template.Database.Context;

public partial class TemplateDbContext : DbContext
{
    public TemplateDbContext(DbContextOptions<TemplateDbContext> options) : base(options)
    {
    }

    public virtual DbSet<Item> Items { get; set; } = null!;

    public virtual DbSet<PlatformUserSnapshot> PlatformUserSnapshots { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.AddOutbox();
        modelBuilder.AddPlatformUserSnapshots();

        modelBuilder.Entity<Item>(entity =>
        {
            entity.ToTable("Items");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Entitled).HasMaxLength(200).IsRequired();
        });
    }
}
