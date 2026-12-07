namespace SmartMess.Persistence.Repositories.Interfaces.Meals;

public interface IMealTypeRepository : IGenericRepository<MealType>
{
    Task<List<MealType>> GetAllAsync();
    Task<bool> NameExistsAsync(string name, int? exceptId);
    Task<bool> AnyOtherActiveAsync(int? exceptId);
}
