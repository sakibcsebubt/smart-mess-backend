namespace SmartMess.Persistence.Repositories.Implementations.Users;

public class UserRepository(SmartMessDbContext db) : GenericRepository<User>(db), IUserRepository
{
    public Task<User?> FindByUsernameAsync(string username) =>
        Db.Users.Include(u => u.Member).SingleOrDefaultAsync(u => u.Username == username);

    public Task<User?> FindWithMemberAsync(int id) =>
        Db.Users.Include(u => u.Member).SingleOrDefaultAsync(u => u.Id == id);

    public Task RegisterFailedLoginAsync(int id, int maxFailures, DateTimeOffset lockedUntil) =>
        Db.Users.Where(u => u.Id == id).ExecuteUpdateAsync(s => s
            .SetProperty(u => u.LockedUntil, u => u.FailedLogins + 1 >= maxFailures ? lockedUntil : u.LockedUntil)
            .SetProperty(u => u.FailedLogins, u => u.FailedLogins + 1 >= maxFailures ? 0 : u.FailedLogins + 1));

    public Task<bool> IsSessionValidAsync(int id, Guid stamp) =>
        Db.Users.AnyAsync(u => u.Id == id && u.SecurityStamp == stamp && u.IsActive);

    public Task<bool> UsernameExistsAsync(string username, int? exceptId) =>
        Db.Users.AnyAsync(u => u.Username == username && u.Id != exceptId);

    public Task<bool> OwnerExistsAsync() =>
        Db.Users.AnyAsync(u => u.Role == UserRole.Owner);

    public Task<int?> GetActiveIdByMemberAsync(int memberId) =>
        Db.Users.Where(u => u.MemberId == memberId && u.IsActive).Select(u => (int?)u.Id).FirstOrDefaultAsync();

    public Task<List<int>> GetActiveIdsAsync() =>
        Db.Users.Where(u => u.IsActive).Select(u => u.Id).ToListAsync();
}
