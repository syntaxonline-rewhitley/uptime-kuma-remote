using Microsoft.EntityFrameworkCore;

namespace UptimeKumaRemoteServices.Repository
{
    public class MonitorDbContext : DbContext
    {
        public MonitorDbContext(DbContextOptions<MonitorDbContext> options) : base(options)
        {
        }

        public DbSet<MonitorDefinition> Monitors => Set<MonitorDefinition>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MonitorDefinition>(monitor =>
            {
                monitor.HasKey(m => m.Id);
                monitor.Property(m => m.Id).ValueGeneratedOnAdd();
                monitor.Property(m => m.MonitorType).IsRequired().HasMaxLength(50);
                monitor.Property(m => m.NotificationUrl).IsRequired().HasMaxLength(2048);
                monitor.Property(m => m.Configuration).IsRequired();
            });
        }
    }
}
