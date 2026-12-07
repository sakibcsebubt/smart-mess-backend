namespace SmartMess.Application.Dto.Response.Notifications;

public record NotificationListDto(int Unread, IReadOnlyList<NotificationDto> Items);
