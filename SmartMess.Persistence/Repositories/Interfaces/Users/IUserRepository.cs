namespace SmartMess.Persistence.Repositories.Interfaces.Users;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> FindByUsernameAsync(string username);
    Task<User?> FindWithMemberAsync(int id);
    /// <summary>One atomic statement, so parallel guesses are all counted.</summary>
    Task RegisterFailedLoginAsync(int id, int maxFailures, DateTimeOffset lockedUntil);
    Task<bool> IsSessionValidAsync(int id, Guid stamp);
    Task<bool> UsernameExistsAsync(string username, int? exceptId);
    Task<bool> OwnerExistsAsync();
    Task<int?> GetActiveIdByMemberAsync(int memberId);
    Task<List<int>> GetActiveIdsAsync();
}
