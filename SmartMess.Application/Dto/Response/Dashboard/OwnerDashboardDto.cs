namespace SmartMess.Application.Dto.Response.Dashboard;

public record OwnerDashboardDto(
    string Month, string MonthLabel, int ActiveMembers, decimal TodayMeals, IReadOnlyList<NamedAmount> TodayByType,
    decimal MonthMeals, FundSummary Fund, decimal MealRate, decimal Rent, decimal Khala, decimal Utilities,
    decimal TotalExpenses, decimal Payments, decimal Outstanding,
    IReadOnlyList<NamedAmount> MealsByMember, IReadOnlyList<NamedAmount> DepositsByMember, IReadOnlyList<NamedAmount> ExpenseBreakdown,
    IReadOnlyList<BalanceDto> Balances, IReadOnlyList<TrendDto> Trend,
    IReadOnlyList<RecentBazarDto> RecentBazar, IReadOnlyList<ActivityDto> RecentActivity);
