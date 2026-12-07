namespace SmartMess.Persistence.Data.Configurations;

public class BillShareConfiguration : IEntityTypeConfiguration<BillShare>
{
    public void Configure(EntityTypeBuilder<BillShare> builder)
    {
        builder.HasIndex(x => new { x.BillId, x.MemberId }).IsUnique();
    }
}
