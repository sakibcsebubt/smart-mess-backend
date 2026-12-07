namespace SmartMess.Persistence.Repositories.Implementations.Activities;

public class ActivityLogRepository(SmartMessDbContext db) : GenericRepository<ActivityLog>(db), IActivityLogRepository
{
    public Task<List<ActivityLog>> GetRecentAsync(int count) =>
        Db.ActivityLogs.AsNoTracking().OrderByDescending(l => l.Id).Take(count).ToListAsync();

    public async Task<(List<ActivityLog> Items, int Total)> SearchAsync(ActivityFilter filter, int page, int pageSize)
    {
        var rows = Db.ActivityLogs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Module)) rows = rows.Where(l => l.Module == filter.Module);
        if (filter.Action is { } action) rows = rows.Where(l => l.Action == action);
        if (filter.From is { } from) rows = rows.Where(l => l.At >= from);
        if (filter.Before is { } before) rows = rows.Where(l => l.At < before);
        if (!string.IsNullOrWhiteSpace(filter.Search)) { var text = filter.Search.Trim(); rows = rows.Where(l => l.Summary.Contains(text)); }
        var total = await rows.CountAsync();
        return (await rows.OrderByDescending(l => l.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(), total);
    }
}
