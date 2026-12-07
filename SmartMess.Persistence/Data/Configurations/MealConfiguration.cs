namespace SmartMess.Persistence.Data.Configurations;

public class MealConfiguration : IEntityTypeConfiguration<Meal>
{
    public void Configure(EntityTypeBuilder<Meal> builder)
    {
        builder.Property(x => x.Quantity).HasPrecision(4, 1);
        builder.HasIndex(x => new { x.MemberId, x.Date, x.MealTypeId }).IsUnique();
        builder.HasIndex(x => x.Date);
    }
}
