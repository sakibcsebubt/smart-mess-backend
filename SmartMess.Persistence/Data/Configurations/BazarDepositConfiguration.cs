namespace SmartMess.Persistence.Data.Configurations;

public class BazarDepositConfiguration : IEntityTypeConfiguration<BazarDeposit>
{
    public void Configure(EntityTypeBuilder<BazarDeposit> builder)
    {
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasIndex(x => x.Date);
        builder.HasIndex(x => new { x.MemberId, x.Date });
    }
}
