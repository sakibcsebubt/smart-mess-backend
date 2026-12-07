namespace SmartMess.Persistence.Repositories.Interfaces.Activities;

public interface IActivityLogRepository : IGenericRepository<ActivityLog>
{
    Task<(List<ActivityLog> Items, int Total)> SearchAsync(ActivityFilter filter, int page, int pageSize);
    Task<List<ActivityLog>> GetRecentAsync(int count);
}
