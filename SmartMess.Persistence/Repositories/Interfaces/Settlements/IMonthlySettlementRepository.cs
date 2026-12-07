namespace SmartMess.Persistence.Repositories.Interfaces.Settlements;

public interface IMonthlySettlementRepository : IGenericRepository<MonthlySettlement>
{
    /// <summary>The closing of a month, unless it was reopened.</summary>
    Task<MonthlySettlement?> FindActiveAsync(int period);
    Task<List<MonthlySettlement>> GetActiveUntilAsync(int period);
    Task<Dictionary<int, DateTimeOffset>> GetClosedMonthsAsync();
    Task<int?> GetLastClosedPeriodAsync();
}
