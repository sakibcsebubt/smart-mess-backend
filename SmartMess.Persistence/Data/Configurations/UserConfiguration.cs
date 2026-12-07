namespace SmartMess.Persistence.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(x => x.Username).HasMaxLength(50);
        builder.HasIndex(x => x.Username).IsUnique();
        builder.HasOne(x => x.Member).WithOne(x => x.User).HasForeignKey<User>(x => x.MemberId);
    }
}
