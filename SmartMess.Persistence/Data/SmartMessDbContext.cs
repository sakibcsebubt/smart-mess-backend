namespace SmartMess.Persistence.Data;

public class SmartMessDbContext(DbContextOptions<SmartMessDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<MealType> MealTypes => Set<MealType>();
    public DbSet<Meal> Meals => Set<Meal>();
    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();
    public DbSet<BazarTransaction> BazarTransactions => Set<BazarTransaction>();
    public DbSet<BazarItem> BazarItems => Set<BazarItem>();
    public DbSet<BazarDeposit> BazarDeposits => Set<BazarDeposit>();
    public DbSet<Bill> Bills => Set<Bill>();
    public DbSet<BillShare> BillShares => Set<BillShare>();
    public DbSet<BillPayout> BillPayouts => Set<BillPayout>();
    public DbSet<MemberPayment> MemberPayments => Set<MemberPayment>();
    public DbSet<MonthlySettlement> MonthlySettlements => Set<MonthlySettlement>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<SystemSettings> SystemSettings => Set<SystemSettings>();
    public DbSet<StoredFile> StoredFiles => Set<StoredFile>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<decimal>().HavePrecision(18, 2);
        builder.Properties<string>().HaveMaxLength(300);
        builder.Properties<UserRole>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<CategoryGroup>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<BillKind>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<ShareRule>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<DepositKind>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<PaymentType>().HaveConversion<string>().HaveMaxLength(30);
        builder.Properties<LogAction>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<NotificationType>().HaveConversion<string>().HaveMaxLength(20);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(SmartMessDbContext).Assembly);

        // History must survive, so nothing cascades except pure child rows.
        Type[] parents = [typeof(BazarTransaction), typeof(Bill)];
        Type[] children = [typeof(BazarItem), typeof(BillShare)];
        foreach (var key in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            if (!(children.Contains(key.DeclaringEntityType.ClrType) && parents.Contains(key.PrincipalEntityType.ClrType)))
                key.DeleteBehavior = DeleteBehavior.Restrict;
    }
}
