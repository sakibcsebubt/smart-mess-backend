namespace SmartMess.Persistence.Data.Configurations;

public class MonthlySettlementConfiguration : IEntityTypeConfiguration<MonthlySettlement>
{
    public void Configure(EntityTypeBuilder<MonthlySettlement> builder)
    {
        builder.Property(x => x.SnapshotJson).HasMaxLength(-1);
        builder.HasIndex(x => x.Period).IsUnique().HasFilter("[ReopenedAt] IS NULL");
    }
}
