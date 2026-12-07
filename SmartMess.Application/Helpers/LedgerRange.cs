namespace SmartMess.Application.Helpers;

public static class LedgerRange
{
    /// <summary>Explicit dates win over the month. Without either, the current month is used.</summary>
    public static async Task<(DateOnly From, DateOnly To)> RangeAsync(this MessContext mess, LedgerQuery query) =>
        query.From is null && query.To is null
            ? await mess.RangeAsync(await mess.ParsePeriodAsync(query.Month))
            : (query.From ?? DateOnly.MinValue, query.To ?? DateOnly.MaxValue);
}
