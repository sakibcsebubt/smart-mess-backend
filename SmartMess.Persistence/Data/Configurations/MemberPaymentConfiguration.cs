namespace SmartMess.Persistence.Data.Configurations;

public class MemberPaymentConfiguration : IEntityTypeConfiguration<MemberPayment>
{
    public void Configure(EntityTypeBuilder<MemberPayment> builder)
    {
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasIndex(x => x.Date);
        builder.HasIndex(x => new { x.MemberId, x.Date });
    }
}
