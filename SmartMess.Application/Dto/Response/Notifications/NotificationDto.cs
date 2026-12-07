namespace SmartMess.Application.Dto.Response.Notifications;

public record NotificationDto(long Id, NotificationType Type, string Title, string Body, DateTimeOffset CreatedAt, bool IsRead);
