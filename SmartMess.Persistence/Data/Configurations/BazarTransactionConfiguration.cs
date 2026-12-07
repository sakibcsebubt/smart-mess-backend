namespace SmartMess.Persistence.Data.Configurations;

public class BazarTransactionConfiguration : IEntityTypeConfiguration<BazarTransaction>
{
    public void Configure(EntityTypeBuilder<BazarTransaction> builder)
    {
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasIndex(x => x.Date);
        builder.HasOne(x => x.PurchasedBy).WithMany().HasForeignKey(x => x.PurchasedById);
        builder.HasOne(x => x.PaidBy).WithMany().HasForeignKey(x => x.PaidById);
        builder.HasMany(x => x.Items).WithOne(x => x.Transaction).HasForeignKey(x => x.BazarTransactionId).OnDelete(DeleteBehavior.Cascade);
    }
}
