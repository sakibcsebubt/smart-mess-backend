namespace SmartMess.Persistence.Data.Configurations;

public class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLog>
{
    public void Configure(EntityTypeBuilder<ActivityLog> builder)
    {
        builder.Property(x => x.OldValues).HasMaxLength(-1);
        builder.Property(x => x.NewValues).HasMaxLength(-1);
        builder.Property(x => x.Module).HasMaxLength(40);
        builder.HasIndex(x => x.At);
        builder.HasIndex(x => new { x.Module, x.At });
    }
}
