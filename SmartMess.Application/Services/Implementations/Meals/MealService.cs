using static SmartMess.Application.Mappers.Meals.MealMapper;

namespace SmartMess.Application.Services.Implementations.Meals;

public class MealService(IUnitOfWork unitOfWork, MessContext mess, Recorder recorder, IUserContext user) : IMealService
{
    public async Task<MealDayDto> GetDayAsync(DateOnly? requested)
    {
        var date = requested ?? await mess.TodayAsync();
        var members = await PresentAsync(date);
        var meals = await unitOfWork.Meals.GetByDateAsync(date);
        var ids = members.Select(m => m.Id).ToHashSet();
        var previous = (await unitOfWork.Meals.GetByDateAsync(date.AddDays(-1))).Where(m => ids.Contains(m.MemberId)).ToList();
        var used = meals.Where(m => m.Quantity > 0).Select(m => m.MealTypeId).ToHashSet();
        var types = (await TypesAsync()).Where(t => t.IsActive || used.Contains(t.Id)).ToList();
        var closed = await mess.LastClosedAsync();

        return new MealDayDto(date, meals.Count > 0, closed is { } c && await mess.PeriodOfAsync(date) <= c, types, members,
            meals.Select(ToEntry).ToList(), previous.Select(ToEntry).ToList(), meals.Sum(m => m.Quantity));
    }

    /// <summary>Saves the sheet of one day. Saving it again replaces the quantities, so nothing is counted twice.</summary>
    public async Task<MealDayDto> SaveDayAsync(SaveMealDayRequest request)
    {
        await recorder.WriteAsync(async () =>
        {
            var date = request.Date;
            await mess.EnsureOpenAsync(date);
            if (date > (await mess.TodayAsync()).AddDays(1)) throw AppException.Invalid("Meals can be entered up to tomorrow.");

            var members = (await PresentAsync(date)).ToDictionary(m => m.Id, m => m.Name);
            var types = (await TypesAsync()).ToDictionary(t => t.Id);
            var existing = (await unitOfWork.Meals.FindByDateAsync(date)).ToDictionary(m => (m.MemberId, m.MealTypeId));
            var wasSaved = existing.Count > 0;
            var before = new List<object>();
            var after = new List<object>();

            foreach (var entry in request.Entries)
            {
                if (!members.TryGetValue(entry.MemberId, out var name)) throw AppException.Invalid("A selected member was not in the mess on this date.");
                if (!types.TryGetValue(entry.MealTypeId, out var type)) throw AppException.Invalid("Unknown meal type.");
                var meal = existing.GetValueOrDefault((entry.MemberId, entry.MealTypeId));
                if (meal is not null && meal.Quantity == entry.Quantity) continue;
                if (!type.IsActive && entry.Quantity > (meal?.Quantity ?? 0)) throw AppException.Invalid($"{type.Name} is not active.");

                if (wasSaved) before.Add(new { Member = name, Meal = type.Name, Quantity = meal?.Quantity ?? 0 });
                after.Add(new { Member = name, Meal = type.Name, entry.Quantity });
                if (meal is null) unitOfWork.Meals.Add(meal = new Meal { MemberId = entry.MemberId, MealTypeId = entry.MealTypeId, Date = date });
                meal.Quantity = entry.Quantity;
                meal.UpdatedAt = mess.Now;
            }
            if (after.Count == 0) return;
            recorder.Log("Meals", wasSaved ? LogAction.Updated : LogAction.Created, date.ToString("yyyy-MM-dd"),
                $"Meals of {date:d MMM yyyy} {(wasSaved ? "updated" : "entered")}", wasSaved ? before : null, after, request.Reason);
        });
        return await GetDayAsync(request.Date);
    }

    /// <summary>Everyone sees the totals. Members see only their own daily entries.</summary>
    public async Task<MealMonthDto> GetMonthAsync(string? month, int? memberId)
    {
        memberId = user.ScopeMember(memberId);
        var period = await mess.ParsePeriodAsync(month);
        var (start, end) = await mess.RangeAsync(period);
        var meals = await unitOfWork.Meals.GetRangeAsync(start, end);

        return new MealMonthDto(period.ToString(), start, end, meals.Sum(m => m.Quantity), await TypesAsync(),
            meals.GroupBy(m => (m.MemberId, m.Member.FullName)).Select(g => new MemberMealTotal(g.Key.MemberId, g.Key.FullName, g.Sum(x => x.Quantity)))
                .OrderBy(m => m.Name).ToList(),
            meals.GroupBy(m => m.Date).OrderBy(g => g.Key).Select(g => new DayMealTotal(g.Key, g.Sum(x => x.Quantity))).ToList(),
            meals.Where(m => memberId is null || m.MemberId == memberId).OrderBy(m => m.Date)
                .Select(m => new DatedMealEntry(m.Date, m.MemberId, m.MealTypeId, m.Quantity)).ToList());
    }

    private async Task<List<PersonDto>> PresentAsync(DateOnly date) =>
        (await unitOfWork.Members.GetPresentAsync(date)).Select(m => new PersonDto(m.Id, m.FullName)).ToList();

    private async Task<List<MealTypeDto>> TypesAsync() =>
        (await unitOfWork.MealTypes.GetAllAsync()).Select(SettingsMapper.ToDto).ToList();

}
