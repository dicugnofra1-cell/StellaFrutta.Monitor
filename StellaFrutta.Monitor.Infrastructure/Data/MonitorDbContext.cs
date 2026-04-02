using Microsoft.EntityFrameworkCore;
using StellaFrutta.Monitor.Domain.Entities;

namespace StellaFrutta.Monitor.Infrastructure.Data;

public class MonitorDbContext : DbContext
{
    public MonitorDbContext(DbContextOptions<MonitorDbContext> options)
        : base(options)
    {
    }

    public DbSet<LogMessage> Logs => Set<LogMessage>();

    public DbSet<TraceMessage> Traces => Set<TraceMessage>();

    public DbSet<QueryMessage> Queries => Set<QueryMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LogMessage>(entity =>
        {
            entity.ToTable("Log");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Caa).HasMaxLength(100);
            entity.Property(x => x.CorrelationId).HasMaxLength(200);
            entity.Property(x => x.TimeStamp).HasMaxLength(100);
            entity.Property(x => x.Category).HasMaxLength(500);
            entity.Property(x => x.Message).HasMaxLength(1000);
            entity.Property(x => x.UserName).HasMaxLength(200);
            entity.Property(x => x.MethodName).HasMaxLength(200);
            entity.Property(x => x.HostName).HasMaxLength(200);
            entity.Property(x => x.ServerIpAddress).HasMaxLength(100);

            entity.HasIndex(x => x.CorrelationId).HasDatabaseName("IX_Log_CorrelationId");
            entity.HasIndex(x => x.TimeStamp).HasDatabaseName("IX_Log_TimeStamp");
        });

        modelBuilder.Entity<TraceMessage>(entity =>
        {
            entity.ToTable("Trace");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.RequestQueryString).HasMaxLength(2000);
            entity.Property(x => x.Method).HasMaxLength(500);
            entity.Property(x => x.Host).HasMaxLength(500);
            entity.Property(x => x.Path).HasMaxLength(500);
            entity.Property(x => x.Scheme).HasMaxLength(50);
            entity.Property(x => x.ResponseStatusCode).HasMaxLength(100);
            entity.Property(x => x.Caa).HasMaxLength(100);
            entity.Property(x => x.CorrelationId).HasMaxLength(200);
            entity.Property(x => x.TimeStamp).HasMaxLength(100);

            entity.HasIndex(x => x.CorrelationId).HasDatabaseName("IX_Trace_CorrelationId");
            entity.HasIndex(x => x.TimeStamp).HasDatabaseName("IX_Trace_TimeStamp");
        });

        modelBuilder.Entity<QueryMessage>(entity =>
        {
            entity.ToTable("Query");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.CommandType).HasMaxLength(100);
            entity.Property(x => x.Caa).HasMaxLength(100);
            entity.Property(x => x.CorrelationId).HasMaxLength(200);
            entity.Property(x => x.TimeStamp).HasMaxLength(100);
            entity.Property(x => x.UserName).HasMaxLength(200);

            entity.HasIndex(x => x.CorrelationId).HasDatabaseName("IX_Query_CorrelationId");
            entity.HasIndex(x => x.TimeStamp).HasDatabaseName("IX_Query_TimeStamp");
        });
    }
}
