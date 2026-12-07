namespace SmartMess.Persistence.Repositories.Interfaces.Settings;

public interface IExpenseCategoryRepository : IGenericRepository<ExpenseCategory>
{
    Task<List<ExpenseCategory>> GetAllAsync();
    Task<bool> NameExistsAsync(CategoryGroup group, string name, int? exceptId);
}
