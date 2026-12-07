namespace SmartMess.Persistence.UoW.Interface;

public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IMemberRepository Members { get; }
    IMealTypeRepository MealTypes { get; }
    IMealRepository Meals { get; }
    IExpenseCategoryRepository ExpenseCategories { get; }
    ISystemSettingsRepository Settings { get; }
    IBazarRepository Bazar { get; }
    IBazarDepositRepository Deposits { get; }
    IMemberPaymentRepository Payments { get; }
    IBillRepository Bills { get; }
    IMonthlySettlementRepository Settlements { get; }
    IActivityLogRepository Activities { get; }
    INotificationRepository Notifications { get; }
    IStoredFileRepository Files { get; }

    Task SaveChangesAsync();

    /// <summary>
    /// Runs the work in one transaction, one request at a time. This makes check-then-write safe: two identical
    /// requests cannot both pass the duplicate check, and nothing can be added to a month while it is being closed.
    /// </summary>
    Task<T> ExecuteAsync<T>(Func<Task<T>> work);
}
