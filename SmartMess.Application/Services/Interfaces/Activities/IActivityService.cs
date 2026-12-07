namespace SmartMess.Application.Services.Interfaces.Activities;

public interface IActivityService
{
    Task<PageDto<ActivityDto>> ListAsync(ActivityQuery query);
    Task<List<ActivityDto>> RecentAsync(int count);
}
