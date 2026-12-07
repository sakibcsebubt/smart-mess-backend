namespace SmartMess.Persistence.UoW.Implementation;

public class UnitOfWork(SmartMessDbContext db, IServiceProvider services) : IUnitOfWork
{
    public IUserRepository Users => Get<IUserRepository>();
    public IMemberRepository Members => Get<IMemberRepository>();
    public IMealTypeRepository MealTypes => Get<IMealTypeRepository>();
    public IMealRepository Meals => Get<IMealRepository>();
    public IExpenseCategoryRepository ExpenseCategories => Get<IExpenseCategoryRepository>();
    public ISystemSettingsRepository Settings => Get<ISystemSettingsRepository>();
    public IBazarRepository Bazar => Get<IBazarRepository>();
    public IBazarDepositRepository Deposits => Get<IBazarDepositRepository>();
    public IMemberPaymentRepository Payments => Get<IMemberPaymentRepository>();
    public IBillRepository Bills => Get<IBillRepository>();
    public IMonthlySettlementRepository Settlements => Get<IMonthlySettlementRepository>();
    public IActivityLogRepository Activities => Get<IActivityLogRepository>();
    public INotificationRepository Notifications => Get<INotificationRepository>();
    public IStoredFileRepository Files => Get<IStoredFileRepository>();

    public Task SaveChangesAsync() => db.SaveChangesAsync();

    public async Task<T> ExecuteAsync<T>(Func<Task<T>> work)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync(
            "DECLARE @r int; EXEC @r = sp_getapplock @Resource = 'mess-write', @LockMode = 'Exclusive', @LockTimeout = 15000; IF @r < 0 THROW 50001, 'Another change is still running.', 1;");
        var result = await work();
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return result;
    }

    private T Get<T>() where T : notnull => services.GetRequiredService<T>();
}
