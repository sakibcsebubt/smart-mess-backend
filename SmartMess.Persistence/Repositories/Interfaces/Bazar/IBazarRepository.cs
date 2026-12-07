namespace SmartMess.Persistence.Repositories.Interfaces.Bazar;

public interface IBazarRepository : IGenericRepository<BazarTransaction>
{
    Task<List<BazarTransaction>> SearchAsync(BazarFilter filter);
    Task<BazarTransaction?> FindFullAsync(int id);
    Task<List<BazarTransaction>> GetRecentAsync(int count);
    Task<bool> ExistsSameAsync(DateOnly date, decimal total, int? purchasedById, int? paidById);
    Task<List<BazarItemRow>> GetItemsAsync(DateOnly from, DateOnly to, int? memberId = null);
    Task<List<CategoryTotal>> GetCategoryTotalsAsync(DateOnly from, DateOnly to);
    Task<DateOnly?> GetFirstDateAsync();
}
