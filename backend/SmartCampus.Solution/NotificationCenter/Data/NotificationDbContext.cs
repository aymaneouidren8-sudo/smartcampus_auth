using Microsoft.EntityFrameworkCore;
using NotificationCenter.Models;

namespace NotificationCenter.Data
{
    // ==============================================================================
    // LE CONTEXTE DE DONNÉES (PostgreSQL)
    // ==============================================================================
    public class NotificationDbContext : DbContext
    {
        public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options)
        {
        }

        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Astuce de perf : On force Postgres à générer le timestamp lui-même
            modelBuilder.Entity<Notification>()
                .Property(n => n.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        }
    }
}