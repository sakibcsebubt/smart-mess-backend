using static SmartMess.Application.Mappers.Activities.ActivityMapper;

namespace SmartMess.Application.Services.Implementations.Activities;

/// <summary>Reads the activity log. There is deliberately no way to change it.</summary>
public class ActivityService(IUnitOfWork unitOfWork, MessContext mess) : IActivityService
{
    private const int PageSize = 30;

    public async Task<PageDto<ActivityDto>> ListAsync(ActivityQuery query)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById((await mess.SettingsAsync()).TimeZone);
        DateTimeOffset StartOf(DateOnly date)
        {
            var local = date.ToDateTime(TimeOnly.MinValue);
            return new DateTimeOffset(local, zone.GetUtcOffset(local));
        }

        var filter = new ActivityFilter(query.Module, query.Action,
            query.From is { Year: > 1 } from ? StartOf(from) : null,
            query.To is { } to && to < DateOnly.MaxValue ? StartOf(to.AddDays(1)) : null, query.Search);
        var page = Math.Clamp(query.Page, 1, 100_000);
        var (items, total) = await unitOfWork.Activities.SearchAsync(filter, page, PageSize);
        return new PageDto<ActivityDto>(items.Select(ToDto).ToList(), total, page, PageSize);
    }

    public async Task<List<ActivityDto>> RecentAsync(int count) =>
        (await unitOfWork.Activities.GetRecentAsync(count)).Select(ToDto).ToList();

}
