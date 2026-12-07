namespace SmartMess.Application.Services.Implementations.Notifications;

public class NotificationService(IUnitOfWork unitOfWork, IUserContext user, TimeProvider time) : INotificationService
{
    public async Task<NotificationListDto> ListAsync()
    {
        var latest = await unitOfWork.Notifications.GetLatestAsync(user.Id, 50);
        return new NotificationListDto(await unitOfWork.Notifications.CountUnreadAsync(user.Id), latest.Select(NotificationMapper.ToDto).ToList());
    }

    public Task MarkAllReadAsync() => unitOfWork.Notifications.MarkAllReadAsync(user.Id, time.GetUtcNow());
}
