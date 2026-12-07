namespace SmartMess.Persistence.Data.Configurations;

public class BillConfiguration : IEntityTypeConfiguration<Bill>
{
    public void Configure(EntityTypeBuilder<Bill> builder)
    {
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.Property(x => x.Payee).HasMaxLength(100);
        builder.HasIndex(x => new { x.Period, x.Kind });
        builder.HasIndex(x => x.Period, "UX_Bills_OneRentPerMonth").IsUnique().HasFilter("[Kind] = 'Rent' AND [DeletedAt] IS NULL");
        builder.HasIndex(x => new { x.Period, x.Payee }, "UX_Bills_OneSalaryPerKhala").IsUnique().HasFilter("[Kind] = 'Khala' AND [DeletedAt] IS NULL");
        builder.HasMany(x => x.Shares).WithOne().HasForeignKey(x => x.BillId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Payouts).WithOne(x => x.Bill).HasForeignKey(x => x.BillId);
    }
}
