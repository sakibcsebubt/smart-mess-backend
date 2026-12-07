namespace SmartMess.Persistence.Repositories.Implementations.Bills;

public class BillRepository(SmartMessDbContext db) : GenericRepository<Bill>(db), IBillRepository
{
    public Task<Bill?> FindFullAsync(int id) =>
        Full().SingleOrDefaultAsync(b => b.Id == id);

    public Task<List<Bill>> GetByKindAsync(BillKind kind) =>
        Full().AsNoTracking().Where(b => b.Kind == kind).OrderByDescending(b => b.Period).ThenByDescending(b => b.Id).ToListAsync();

    public Task<List<Bill>> GetByMonthAsync(BillKind kind, int period) =>
        Full().AsNoTracking().Where(b => b.Kind == kind && b.Period == period).OrderByDescending(b => b.Date).ThenByDescending(b => b.Id).ToListAsync();

    public Task<List<Bill>> GetUnpaidBeforeAsync(BillKind kind, int period) =>
        Full().AsNoTracking().Where(b => b.Kind == kind && b.Period < period && b.Total > b.Payouts.Sum(p => p.Amount)).OrderBy(b => b.Period).ToListAsync();

    public Task<List<Bill>> GetPeriodsAsync(int first, int last) =>
        Db.Bills.AsNoTracking().Include(b => b.Category).Include(b => b.Shares).Where(b => b.Period >= first && b.Period <= last).OrderBy(b => b.Id).ToListAsync();

    public Task<bool> RentExistsAsync(int period) =>
        Db.Bills.AnyAsync(b => b.Kind == BillKind.Rent && b.Period == period);

    public Task<bool> KhalaExistsAsync(int period, string payee) =>
        Db.Bills.AnyAsync(b => b.Kind == BillKind.Khala && b.Period == period && b.Payee == payee);

    public Task<bool> UtilityExistsAsync(int period, int? categoryId, decimal amount) =>
        Db.Bills.AnyAsync(b => b.Kind == BillKind.Utility && b.Period == period && b.CategoryId == categoryId && b.BaseAmount == amount);

    public Task<BillPayout?> FindPayoutAsync(int id) =>
        Db.BillPayouts.Include(p => p.Bill.Category).SingleOrDefaultAsync(p => p.Id == id);

    public void AddPayout(BillPayout payout) => Db.BillPayouts.Add(payout);

    public Task<int?> GetFirstPeriodAsync() =>
        Db.Bills.MinAsync(b => (int?)b.Period);

    private IQueryable<Bill> Full() =>
        Db.Bills.Include(b => b.Category).Include(b => b.Shares).ThenInclude(s => s.Member).Include(b => b.Payouts);
}
