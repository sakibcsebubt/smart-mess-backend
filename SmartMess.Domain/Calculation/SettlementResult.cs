namespace SmartMess.Domain.Calculation;

public record SettlementResult(
    string Period, string PeriodLabel, DateOnly Start, DateOnly End,
    IReadOnlyList<PoolLine> MealExpenses, decimal MealExpenseTotal, decimal TotalMeals, decimal MealRate,
    FundSummary Fund, SettlementTotals Totals,
    IReadOnlyList<MemberSettlement> Members, IReadOnlyList<string> Problems);
