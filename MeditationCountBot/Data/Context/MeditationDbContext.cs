using MeditationCountBot.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MeditationCountBot.Data.Context;

public class MeditationDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MeditationDbContext"/> class.
    /// </summary>
    /// <param name="options">Database options.</param>
    public MeditationDbContext(DbContextOptions options)
        : base(options)
    {
    }

    public virtual DbSet<ChatModel> Chats { get; set; }
    public virtual DbSet<UserModel> Users { get; set; }
    public virtual DbSet<ChatUserModel> ChatUsers { get; set; }
    public virtual DbSet<SessionRecordModel> SessionRecords { get; set; }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = new CancellationToken())
    {
        foreach (var entity in ChangeTracker
                     .Entries()
                     .Where(x => x.Entity is BaseEntityModel && x.State == EntityState.Added)
                     .Select(x => x.Entity)
                     .Cast<BaseEntityModel>())
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
        }

        foreach (var entity in ChangeTracker
                     .Entries()
                     .Where(x => x.Entity is BaseEntityModel && x.State == EntityState.Modified)
                     .Select(x => x.Entity)
                     .Cast<BaseEntityModel>())
        {
            entity.UpdatedAt = DateTime.UtcNow;
        }

        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SessionRecordModel>(entity =>
        {
            entity.HasIndex(e => e.MessageId);
            entity.HasIndex(e => e.RecordedAt);
        });
        
        modelBuilder.Entity<ChatModel>()
            .Property(e => e.YesterdayTime)
            .HasConversion<TimeSpanToStringConverter>()
            .HasDefaultValue(TimeSpan.Zero);
        
        modelBuilder.Entity<ChatModel>()
            .Property(e => e.TotalTime)
            .HasConversion<TimeSpanToStringConverter>()
            .HasDefaultValue(TimeSpan.Zero);
        
        modelBuilder.Entity<ChatModel>()
            .Property(e => e.BestTime)
            .HasConversion<TimeSpanToStringConverter>()
            .HasDefaultValue(TimeSpan.Zero);
        
        modelBuilder.Entity<ChatModel>()
            .Property(e => e.TimeZone)
            .HasConversion<TimeSpanToStringConverter>()
            .HasDefaultValue(TimeSpan.Zero);
        
        modelBuilder.Entity<ChatModel>()
            .Property(e => e.Language)
            .HasDefaultValue("ru");
        
        modelBuilder.Entity<ChatUserModel>()
            .Property(e => e.TotalTime)
            .HasConversion<TimeSpanToStringConverter>()
            .HasDefaultValue(TimeSpan.Zero);
    }
}