namespace SmartMess.Persistence.Repositories.Implementations.Meals;

public class MealRepository(SmartMessDbContext db) : GenericRepository<Meal>(db), IMealRepository
{
    public Task<List<Meal>> GetByDateAsync(DateOnly date) =>
        Db.Meals.AsNoTracking().Where(m => m.Date == date).ToListAsync();

    public Task<List<Meal>> FindByDateAsync(DateOnly date) =>
        Db.Meals.Where(m => m.Date == date).ToListAsync();

    public Task<List<Meal>> GetRangeAsync(DateOnly from, DateOnly to, int? memberId = null) =>
        Db.Meals.AsNoTracking().Include(m => m.Member)
            .Where(m => m.Date >= from && m.Date <= to && m.Quantity > 0 && (memberId == null || m.MemberId == memberId)).ToListAsync();

    public Task<List<MemberDayMeals>> GetDailyTotalsAsync(DateOnly from, DateOnly to, int? memberId = null) =>
        Db.Meals.Where(m => m.Date >= from && m.Date <= to && m.Quantity > 0 && (memberId == null || m.MemberId == memberId))
            .GroupBy(m => new { m.MemberId, m.Date }).OrderBy(g => g.Key.Date)
            .Select(g => new MemberDayMeals(g.Key.MemberId, g.Key.Date, g.Sum(m => m.Quantity))).ToListAsync();

    public Task<List<NameTotal>> GetTotalsByTypeAsync(DateOnly date) =>
        Db.Meals.Where(m => m.Date == date && m.Quantity > 0)
            .GroupBy(m => new { m.MealType.Name, m.MealType.SortOrder }).OrderBy(g => g.Key.SortOrder)
            .Select(g => new NameTotal(g.Key.Name, g.Sum(m => m.Quantity))).ToListAsync();

    public Task<bool> AnyOutsideAsync(int memberId, DateOnly joining, DateOnly? leaving) =>
        Db.Meals.AnyAsync(m => m.MemberId == memberId && m.Quantity > 0 && (m.Date < joining || m.Date > leaving));

    public Task<DateOnly?> GetFirstDateAsync() =>
        Db.Meals.Where(m => m.Quantity > 0).MinAsync(m => (DateOnly?)m.Date);
}
