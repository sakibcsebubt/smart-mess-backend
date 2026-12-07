using Microsoft.AspNetCore.Mvc;

namespace SmartMess.WebAPI.Controllers.Notifications;

[ApiController, Route("api/notifications")]
public class NotificationsController(INotificationService notifications) : ControllerBase
{
    [HttpGet, MembersAllowed]
    public Task<NotificationListDto> List() => notifications.ListAsync();

    [HttpPost("read"), MembersAllowed]
    public Task MarkAllRead() => notifications.MarkAllReadAsync();
}
