namespace SmartMess.Application.Services.Implementations.Dashboard;

public class DashboardService(IUnitOfWork unitOfWork, MessContext mess, ISettlementService settlements, IActivityService activity, IUserContext user) : IDashboardService
{
    public async Task<OwnerDashboardDto> GetOwnerAsync(string? month)
    {
        var period = await mess.ParsePeriodAsync(month);
        var today = await mess.TodayAsync();
        var result = await settlements.CalculateAsync(period);
        var todayByType = (await unitOfWork.Meals.GetTotalsByTypeAsync(today)).Select(t => new NamedAmount(t.Name, t.Total)).ToList();
        var bills = await unitOfWork.Bills.GetPeriodsAsync(period.Key, period.Key);
        decimal Bills(BillKind kind, CategoryGroup? group = null) =>
            bills.Where(b => b.Kind == kind && (group is null || b.Category?.Group == group)).Sum(b => b.Total);

        return new OwnerDashboardDto(
            result.Period, result.PeriodLabel,
            await unitOfWork.Members.CountActiveAsync(today),
            todayByType.Sum(t => t.Amount), todayByType, result.TotalMeals, result.Fund, result.MealRate,
            Bills(BillKind.Rent), Bills(BillKind.Khala), Bills(BillKind.Utility),
            result.Totals.Expenses, result.Totals.Payments, result.Totals.Outstanding,
            result.Members.Where(m => m.Meals > 0).OrderByDescending(m => m.Meals).Select(m => new NamedAmount(m.Name, m.Meals)).ToList(),
            result.Members.Where(m => m.Deposited != 0).OrderByDescending(m => m.Deposited).Select(m => new NamedAmount(m.Name, m.Deposited)).ToList(),
            new NamedAmount[]
            {
                new("Bazar", result.Fund.Spent), new("House rent", Bills(BillKind.Rent)), new("Khala", Bills(BillKind.Khala)),
                new("Utilities", Bills(BillKind.Utility, CategoryGroup.Utility)), new("Household", Bills(BillKind.Utility, CategoryGroup.Household)),
            }.Where(x => x.Amount > 0).ToList(),
            result.Members.OrderByDescending(m => m.Balance).Select(m => new BalanceDto(m.MemberId, m.Name, m.TotalPayable, m.Payments, m.Balance)).ToList(),
            await TrendAsync(period, 6), await RecentBazarAsync(), await activity.RecentAsync(6));
    }

    public async Task<MemberDashboardDto> GetMineAsync(string? month)
    {
        var memberId = user.MemberId ?? throw AppException.Invalid("This account is not linked to a member.");
        var statement = await settlements.GetStatementAsync(month, memberId);
        var fund = await settlements.GetFundAsync(month);
        var today = await mess.TodayAsync();
        var daily = (await unitOfWork.Meals.GetDailyTotalsAsync(statement.Start, statement.End, memberId))
            .Select(m => new DayMealTotal(m.Date, m.Quantity)).ToList();
        return new MemberDashboardDto(statement, fund.Fund,
            (await unitOfWork.Meals.GetByDateAsync(today)).Where(m => m.MemberId == memberId).Sum(m => m.Quantity), daily, await RecentBazarAsync());
    }

    private async Task<List<TrendDto>> TrendAsync(Period last, int count)
    {
        var day = (await mess.SettingsAsync()).MonthStartDay;
        var first = last;
        for (var i = 1; i < count; i++) first = first.Previous;
        var (from, to) = (first.Start(day), last.End(day));

        var deposits = (await unitOfWork.Deposits.GetRangeAsync(from, to))
            .Select(d => (d.Date, Amount: d.Kind == DepositKind.Deposit ? d.Amount : -d.Amount));
        // Allocations and adjustments move no cash.
        var payments = (await unitOfWork.Payments.GetRangeAsync(from, to))
            .Where(p => p.Type is not (PaymentType.BazarAllocation or PaymentType.Adjustment))
            .Select(p => (p.Date, Amount: PaymentMapper.Effect(p)));
        var income = deposits.Concat(payments).ToList();
        var bazar = await unitOfWork.Bazar.GetItemsAsync(from, to);
        var bills = (await unitOfWork.Bills.GetPeriodsAsync(first.Key, last.Key))
            .GroupBy(b => b.Period).ToDictionary(g => g.Key, g => g.Sum(b => b.Total));

        var list = new List<TrendDto>();
        for (var p = first; p <= last; p = p.Next)
            list.Add(new TrendDto(p.ToString(), p.Label[..3],
                income.Where(x => Period.FromDate(x.Date, day) == p).Sum(x => x.Amount),
                bazar.Where(x => Period.FromDate(x.Date, day) == p).Sum(x => x.Total) + bills.GetValueOrDefault(p.Key)));
        return list;
    }

    private async Task<List<RecentBazarDto>> RecentBazarAsync() =>
        (await unitOfWork.Bazar.GetRecentAsync(5))
        .Select(t => new RecentBazarDto(t.Id, t.Date, string.Join(", ", t.Items.OrderBy(i => i.Id).Select(i => i.Name)), t.PurchasedBy?.FullName, t.Total)).ToList();
}
