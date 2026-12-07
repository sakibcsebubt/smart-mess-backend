namespace SmartMess.Application.Dto.Response.Dashboard;

public record MemberDashboardDto(
    StatementDto Statement, FundSummary Fund, decimal TodayMeals, IReadOnlyList<DayMealTotal> DailyMeals, IReadOnlyList<RecentBazarDto> RecentBazar);
