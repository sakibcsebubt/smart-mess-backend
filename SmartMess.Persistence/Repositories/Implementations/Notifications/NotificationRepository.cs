namespace SmartMess.Persistence.Repositories.Implementations.Notifications;

public class NotificationRepository(SmartMessDbContext db) : GenericRepository<Notification>(db), INotificationRepository
{
    public Task<List<Notification>> GetLatestAsync(int userId, int count) =>
        Db.Notifications.AsNoTracking().Where(n => n.UserId == userId).OrderByDescending(n => n.Id).Take(count).ToListAsync();

    public Task<int> CountUnreadAsync(int userId) =>
        Db.Notifications.CountAsync(n => n.UserId == userId && n.ReadAt == null);

    public Task MarkAllReadAsync(int userId, DateTimeOffset readAt) =>
        Db.Notifications.Where(n => n.UserId == userId && n.ReadAt == null).ExecuteUpdateAsync(s => s.SetProperty(n => n.ReadAt, readAt));
}
