namespace SmartMess.Persistence.Repositories.Implementations.Deposits;

public class BazarDepositRepository(SmartMessDbContext db) : GenericRepository<BazarDeposit>(db), IBazarDepositRepository
{
    public Task<BazarDeposit?> FindWithMemberAsync(int id) =>
        Db.BazarDeposits.Include(x => x.Member).SingleOrDefaultAsync(x => x.Id == id);

    public Task<List<BazarDeposit>> GetRangeAsync(DateOnly from, DateOnly to, int? memberId = null) =>
        Db.BazarDeposits.AsNoTracking().Include(x => x.Member)
            .Where(x => x.Date >= from && x.Date <= to && (memberId == null || x.MemberId == memberId))
            .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id).ToListAsync();

    public Task<DateOnly?> GetFirstDateAsync() =>
        Db.BazarDeposits.MinAsync(x => (DateOnly?)x.Date);

    public Task<List<BazarDeposit>> GetUntilAsync(DateOnly to) =>
        Db.BazarDeposits.AsNoTracking().Where(d => d.Date <= to).ToListAsync();

    public Task<bool> ExistsSameAsync(int memberId, DateOnly date, decimal amount, DepositKind kind) =>
        Db.BazarDeposits.AnyAsync(d => d.MemberId == memberId && d.Date == date && d.Amount == amount && d.Kind == kind);

    public Task<decimal> GetNetAsync(int memberId) =>
        Db.BazarDeposits.Where(d => d.MemberId == memberId).SumAsync(d => d.Kind == DepositKind.Deposit ? d.Amount : -d.Amount);
}
