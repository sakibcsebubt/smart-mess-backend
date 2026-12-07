namespace SmartMess.Persistence.Repositories.Interfaces.Members;

public interface IMemberRepository : IGenericRepository<Member>
{
    Task<List<Member>> GetAllWithUserAsync();
    Task<Member?> FindWithUserAsync(int id);
    Task<List<Member>> GetAllAsync();
    Task<List<Member>> GetPresentAsync(DateOnly date);
    Task<int> CountActiveAsync(DateOnly date);
    Task<int> CountByIdsAsync(IReadOnlyCollection<int> ids);
    Task<string?> GetNameAsync(int id);
}
