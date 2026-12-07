namespace SmartMess.Persistence.Repositories.Interfaces.Notifications;

public interface INotificationRepository : IGenericRepository<Notification>
{
    Task<List<Notification>> GetLatestAsync(int userId, int count);
    Task<int> CountUnreadAsync(int userId);
    Task MarkAllReadAsync(int userId, DateTimeOffset readAt);
}
