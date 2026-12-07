namespace SmartMess.Persistence.Repositories.Implementations.Members;

public class MemberRepository(SmartMessDbContext db) : GenericRepository<Member>(db), IMemberRepository
{
    public Task<List<Member>> GetAllWithUserAsync() =>
        Db.Members.AsNoTracking().Include(m => m.User).OrderByDescending(m => m.IsActive).ThenBy(m => m.FullName).ToListAsync();

    public Task<Member?> FindWithUserAsync(int id) =>
        Db.Members.Include(m => m.User).SingleOrDefaultAsync(m => m.Id == id);

    public Task<List<Member>> GetAllAsync() =>
        Db.Members.AsNoTracking().OrderBy(m => m.FullName).ToListAsync();

    public Task<List<Member>> GetPresentAsync(DateOnly date) =>
        Db.Members.AsNoTracking().Where(m => m.JoiningDate <= date && (m.LeavingDate == null || m.LeavingDate >= date)).OrderBy(m => m.FullName).ToListAsync();

    public Task<int> CountActiveAsync(DateOnly date) =>
        Db.Members.CountAsync(m => m.IsActive && m.JoiningDate <= date && (m.LeavingDate == null || m.LeavingDate >= date));

    public Task<int> CountByIdsAsync(IReadOnlyCollection<int> ids) =>
        Db.Members.CountAsync(m => ids.Contains(m.Id));

    public Task<string?> GetNameAsync(int id) =>
        Db.Members.Where(m => m.Id == id).Select(m => m.FullName).SingleOrDefaultAsync();
}
