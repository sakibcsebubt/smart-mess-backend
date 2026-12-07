namespace SmartMess.Application.Mappers.Activities;

public static class ActivityMapper
{
    public static ActivityDto ToDto(ActivityLog l) => new(l.Id, l.At, l.UserName, l.Module, l.Action, l.Summary, l.OldValues, l.NewValues, l.Reason);
}
