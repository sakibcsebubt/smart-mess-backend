namespace SmartMess.Persistence.Repositories.Implementations.Bazar;

public class BazarRepository(SmartMessDbContext db) : GenericRepository<BazarTransaction>(db), IBazarRepository
{
    public Task<BazarTransaction?> FindFullAsync(int id) =>
        Full().SingleOrDefaultAsync(t => t.Id == id);

    public Task<List<BazarTransaction>> GetRecentAsync(int count) =>
        Db.BazarTransactions.AsNoTracking().Include(t => t.Items).Include(t => t.PurchasedBy).OrderByDescending(t => t.Date).ThenByDescending(t => t.Id).Take(count).ToListAsync();

    public Task<bool> ExistsSameAsync(DateOnly date, decimal total, int? purchasedById, int? paidById) =>
        Db.BazarTransactions.AnyAsync(t => t.Date == date && t.Total == total && t.PurchasedById == purchasedById && t.PaidById == paidById);

    public Task<List<BazarItemRow>> GetItemsAsync(DateOnly from, DateOnly to, int? memberId = null) =>
        Db.BazarItems
            .Where(i => i.Transaction.Date >= from && i.Transaction.Date <= to
                && (memberId == null || i.Transaction.PurchasedById == memberId || i.Transaction.PaidById == memberId))
            .OrderBy(i => i.Transaction.Date).ThenBy(i => i.Id)
            .Select(i => new BazarItemRow(i.Transaction.Date, i.Name, i.Category.Name, i.Category.IncludeInMealRate, i.Quantity, i.Unit,
                i.UnitPrice, i.Total, i.Transaction.PurchasedBy!.FullName, i.Transaction.PaidBy!.FullName)).ToListAsync();

    public Task<List<CategoryTotal>> GetCategoryTotalsAsync(DateOnly from, DateOnly to) =>
        Db.BazarItems.Where(i => i.Transaction.Date >= from && i.Transaction.Date <= to)
            .GroupBy(i => new { i.Category.Name, i.Category.IncludeInMealRate }).OrderByDescending(g => g.Sum(i => i.Total))
            .Select(g => new CategoryTotal(g.Key.Name, g.Key.IncludeInMealRate, g.Count(), g.Sum(i => i.Total))).ToListAsync();

    public Task<DateOnly?> GetFirstDateAsync() =>
        Db.BazarTransactions.MinAsync(t => (DateOnly?)t.Date);

    public Task<List<BazarTransaction>> SearchAsync(BazarFilter filter)
    {
        var rows = Full().AsNoTracking().Where(t => t.Date >= filter.From && t.Date <= filter.To);
        if (filter.CategoryId is { } category) rows = rows.Where(t => t.Items.Any(i => i.CategoryId == category));
        if (filter.MemberId is { } member) rows = rows.Where(t => t.PurchasedById == member || t.PaidById == member);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var text = filter.Search.Trim();
            rows = rows.Where(t => t.Items.Any(i => i.Name.Contains(text)) || t.Notes!.Contains(text));
        }
        return rows.OrderByDescending(t => t.Date).ThenByDescending(t => t.Id).ToListAsync();
    }

    private IQueryable<BazarTransaction> Full() =>
        Db.BazarTransactions.Include(t => t.Items).ThenInclude(i => i.Category).Include(t => t.PurchasedBy).Include(t => t.PaidBy);
}
