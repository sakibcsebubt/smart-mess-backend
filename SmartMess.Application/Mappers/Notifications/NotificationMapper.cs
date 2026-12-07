namespace SmartMess.Application.Mappers.Notifications;

public static class NotificationMapper
{
    public static NotificationDto ToDto(Notification n) => new(n.Id, n.Type, n.Title, n.Body, n.CreatedAt, n.ReadAt != null);
}
