namespace SmartMess.Persistence.Repositories.Implementations.Meals;

public class MealTypeRepository(SmartMessDbContext db) : GenericRepository<MealType>(db), IMealTypeRepository
{
    public Task<List<MealType>> GetAllAsync() =>
        Db.MealTypes.AsNoTracking().OrderBy(t => t.SortOrder).ThenBy(t => t.Id).ToListAsync();

    public Task<bool> NameExistsAsync(string name, int? exceptId) =>
        Db.MealTypes.AnyAsync(t => t.Name == name && t.Id != exceptId);

    public Task<bool> AnyOtherActiveAsync(int? exceptId) =>
        Db.MealTypes.AnyAsync(t => t.IsActive && t.Id != exceptId);
}
