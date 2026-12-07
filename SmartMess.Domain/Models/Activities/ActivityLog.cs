namespace SmartMess.Domain.Models.Activities;

public class ActivityLog
{
    public long Id { get; set; }
    public DateTimeOffset At { get; set; }
    public int? UserId { get; set; }
    public required string UserName { get; set; }
    public required string Module { get; set; }
    public LogAction Action { get; set; }
    public string? EntityId { get; set; }
    public required string Summary { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? Reason { get; set; }
}
