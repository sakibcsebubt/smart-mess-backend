namespace SmartMess.Persistence.Repositories.Implementations.Settings;

public class ExpenseCategoryRepository(SmartMessDbContext db) : GenericRepository<ExpenseCategory>(db), IExpenseCategoryRepository
{
    public Task<List<ExpenseCategory>> GetAllAsync() =>
        Db.ExpenseCategories.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

    public Task<bool> NameExistsAsync(CategoryGroup group, string name, int? exceptId) =>
        Db.ExpenseCategories.AnyAsync(c => c.Group == group && c.Name == name && c.Id != exceptId);
}
