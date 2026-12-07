namespace SmartMess.Application.Helpers;

/// <summary>Settings, the local date and month locking for one request.</summary>
public class MessContext(IUnitOfWork unitOfWork, TimeProvider time)
{
    private SystemSettings? _settings;

    public DateTimeOffset Now => time.GetUtcNow();

    public async Task<SystemSettings> SettingsAsync() =>
        _settings ??= await unitOfWork.Settings.GetAsync();

    public void ForgetSettings() => _settings = null;

    public async Task<DateOnly> TodayAsync()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById((await SettingsAsync()).TimeZone);
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(Now, zone).DateTime);
    }

    public async Task<Period> CurrentPeriodAsync() => await PeriodOfAsync(await TodayAsync());

    public async Task<Period> PeriodOfAsync(DateOnly date) =>
        Period.FromDate(date, (await SettingsAsync()).MonthStartDay);

    public async Task<(DateOnly Start, DateOnly End)> RangeAsync(Period period)
    {
        var day = (await SettingsAsync()).MonthStartDay;
        return (period.Start(day), period.End(day));
    }

    /// <summary>Parses "yyyy-MM". Empty means the current month.</summary>
    public async Task<Period> ParsePeriodAsync(string? text)
    {
        var current = await CurrentPeriodAsync();
        if (string.IsNullOrWhiteSpace(text)) return current;
        if (!Period.TryParse(text, out var period)) throw AppException.Invalid("Month must look like 2026-12.");
        if (period > current.Next) throw AppException.Invalid("This month is too far in the future.");
        return period;
    }

    public async Task<Period?> LastClosedAsync()
    {
        var key = await unitOfWork.Settlements.GetLastClosedPeriodAsync();
        return key is { } k ? new Period(k) : null;
    }

    /// <summary>A closed month locks itself and everything before it.</summary>
    public async Task EnsureOpenAsync(Period period)
    {
        if (await LastClosedAsync() is { } closed && period <= closed)
            throw AppException.Conflict("month_closed", $"{period.Label} is closed. Reopen it before making changes.");
    }

    public async Task EnsureOpenAsync(DateOnly date) => await EnsureOpenAsync(await PeriodOfAsync(date));

    public async Task EnsureNotFutureAsync(DateOnly date)
    {
        if (date > await TodayAsync()) throw AppException.Invalid("The date cannot be in the future.");
    }
}
