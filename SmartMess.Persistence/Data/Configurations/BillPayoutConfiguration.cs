namespace SmartMess.Persistence.Data.Configurations;

public class BillPayoutConfiguration : IEntityTypeConfiguration<BillPayout>
{
    public void Configure(EntityTypeBuilder<BillPayout> builder)
    {
        builder.HasQueryFilter(x => x.DeletedAt == null && x.Bill.DeletedAt == null);
    }
}
