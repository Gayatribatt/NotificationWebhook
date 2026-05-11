using Microsoft.EntityFrameworkCore;
using NotificationWebhookSystem.Models;

namespace NotificationWebhookSystem.Data;

public class WebhookDbContext(DbContextOptions<WebhookDbContext> options) : DbContext(options)
{
    public DbSet<WebhookEvent> WebhookEvents => Set<WebhookEvent>();
    public DbSet<NotificationRecord> Notifications => Set<NotificationRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WebhookEvent>(entity =>
        {
            entity.HasKey(e => e.EventId);
            entity.Property(e => e.Source).HasMaxLength(100).IsRequired();
            entity.Property(e => e.EventType).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Payload).IsRequired();
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(30);
            entity.Property(e => e.LastError).HasMaxLength(2000);
            entity.HasIndex(e => new { e.Status, e.CreatedAt });
            entity.HasIndex(e => e.Source);
            entity.HasMany(e => e.Notifications)
                .WithOne(n => n.WebhookEvent)
                .HasForeignKey(n => n.WebhookEventId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<NotificationRecord>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.Property(n => n.Channel).HasConversion<string>().HasMaxLength(30);
            entity.Property(n => n.Status).HasConversion<string>().HasMaxLength(30);
            entity.Property(n => n.Recipient).HasMaxLength(250).IsRequired();
            entity.Property(n => n.Subject).HasMaxLength(250).IsRequired();
            entity.Property(n => n.Message).HasMaxLength(2000).IsRequired();
            entity.Property(n => n.Error).HasMaxLength(2000);
        });
    }
}
