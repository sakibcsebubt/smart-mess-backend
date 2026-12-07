namespace SmartMess.Application.Dto.Response.Activities;

public record ActivityDto(
    long Id, DateTimeOffset At, string UserName, string Module, LogAction Action, string Summary,
    string? OldValues, string? NewValues, string? Reason);
