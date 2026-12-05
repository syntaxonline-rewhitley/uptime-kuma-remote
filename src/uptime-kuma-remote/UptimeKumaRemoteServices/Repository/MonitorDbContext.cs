using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace UptimeKumaRemoteServices.Repository
{
    public class MonitorDbContext : DbContext
    {
        public MonitorDbContext(DbContextOptions<MonitorDbContext> options) : base(options)
        {
        }

        public DbSet<MonitorDefinition> Monitors => Set<MonitorDefinition>();
        public DbSet<ScheduleDefinition> Schedules => Set<ScheduleDefinition>();
        public DbSet<ScheduleMonitor> ScheduleMonitors => Set<ScheduleMonitor>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuration is a free-form JSON object in the model and a JSON string in the store.
            var configurationConverter = new ValueConverter<object, string>(
                value => ConfigurationToJson(value),
                json => ConfigurationFromJson(json));
            var configurationComparer = new ValueComparer<object>(
                (left, right) => ConfigurationToJson(left) == ConfigurationToJson(right),
                value => ConfigurationToJson(value).GetHashCode(),
                value => ConfigurationFromJson(ConfigurationToJson(value)));

            modelBuilder.Entity<MonitorDefinition>(monitor =>
            {
                monitor.HasKey(m => m.Id);
                monitor.Property(m => m.Id).ValueGeneratedOnAdd();
                monitor.Property(m => m.MonitorType).IsRequired().HasMaxLength(50);
                monitor.Property(m => m.NotificationUrl).IsRequired().HasMaxLength(2048);
                monitor.Property(m => m.Configuration)
                    .IsRequired()
                    .HasConversion(configurationConverter, configurationComparer);
            });

            modelBuilder.Entity<ScheduleDefinition>(schedule =>
            {
                schedule.HasKey(s => s.Id);
                schedule.Property(s => s.Id).ValueGeneratedOnAdd();
                schedule.Property(s => s.IntervalSeconds).IsRequired();
                schedule.Property(s => s.Enabled).IsRequired();
            });

            // A schedule runs many monitors and a monitor can belong to many schedules; neither definition references the other.
            modelBuilder.Entity<ScheduleMonitor>(link =>
            {
                link.HasKey(l => new { l.ScheduleId, l.MonitorId });
                link.HasOne<ScheduleDefinition>().WithMany().HasForeignKey(l => l.ScheduleId).OnDelete(DeleteBehavior.Cascade);
                link.HasOne<MonitorDefinition>().WithMany().HasForeignKey(l => l.MonitorId).OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static string ConfigurationToJson(object? configuration) => JsonSerializer.Serialize(configuration);

        private static object ConfigurationFromJson(string json) => JsonSerializer.Deserialize<JsonElement>(json);
    }
}
