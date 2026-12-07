namespace SmartMess.Persistence.Repositories.Implementations.Settlements;

public class MonthlySettlementRepository(SmartMessDbContext db) : GenericRepository<MonthlySettlement>(db), IMonthlySettlementRepository
{
    public Task<MonthlySettlement?> FindActiveAsync(int period) =>
        Db.MonthlySettlements.SingleOrDefaultAsync(s => s.Period == period && s.ReopenedAt == null);

    public Task<List<MonthlySettlement>> GetActiveUntilAsync(int period) =>
        Db.MonthlySettlements.AsNoTracking().Where(s => s.ReopenedAt == null && s.Period <= period).ToListAsync();

    public Task<Dictionary<int, DateTimeOffset>> GetClosedMonthsAsync() =>
        Db.MonthlySettlements.Where(s => s.ReopenedAt == null).ToDictionaryAsync(s => s.Period, s => s.ClosedAt);

    public Task<int?> GetLastClosedPeriodAsync() =>
        Db.MonthlySettlements.Where(s => s.ReopenedAt == null).MaxAsync(s => (int?)s.Period);
}
