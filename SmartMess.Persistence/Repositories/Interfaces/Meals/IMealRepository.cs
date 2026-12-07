namespace SmartMess.Persistence.Repositories.Interfaces.Meals;

public interface IMealRepository : IGenericRepository<Meal>
{
    Task<List<Meal>> GetByDateAsync(DateOnly date);
    /// <summary>Tracked, for saving the sheet of a day.</summary>
    Task<List<Meal>> FindByDateAsync(DateOnly date);
    Task<List<Meal>> GetRangeAsync(DateOnly from, DateOnly to, int? memberId = null);
    Task<List<MemberDayMeals>> GetDailyTotalsAsync(DateOnly from, DateOnly to, int? memberId = null);
    Task<List<NameTotal>> GetTotalsByTypeAsync(DateOnly date);
    Task<bool> AnyOutsideAsync(int memberId, DateOnly joining, DateOnly? leaving);
    Task<DateOnly?> GetFirstDateAsync();
}
