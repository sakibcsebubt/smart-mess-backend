namespace SmartMess.Persistence.Data.Configurations;

public class ExpenseCategoryConfiguration : IEntityTypeConfiguration<ExpenseCategory>
{
    public void Configure(EntityTypeBuilder<ExpenseCategory> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(60);
        builder.HasIndex(x => new { x.Group, x.Name }).IsUnique();
    }
}
