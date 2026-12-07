namespace SmartMess.Persistence.Data.Configurations;

public class BazarItemConfiguration : IEntityTypeConfiguration<BazarItem>
{
    public void Configure(EntityTypeBuilder<BazarItem> builder)
    {
        builder.HasQueryFilter(x => x.Transaction.DeletedAt == null);
        builder.Property(x => x.Quantity).HasPrecision(10, 3);
        builder.Property(x => x.Unit).HasMaxLength(20);
    }
}
