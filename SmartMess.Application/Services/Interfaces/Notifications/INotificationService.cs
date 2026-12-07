namespace SmartMess.Application.Services.Interfaces.Notifications;

public interface INotificationService
{
    Task<NotificationListDto> ListAsync();
    Task MarkAllReadAsync();
}
