namespace SmartMess.Application.Dto.Response.Settlements;

public record StatementDto(
    string MessName, string Currency, bool IsClosed, string Month, string MonthLabel, DateOnly Start, DateOnly End,
    decimal MealRate, decimal MealExpenseTotal, decimal TotalMeals, MemberSettlement Member,
    IReadOnlyList<PaymentDto> Payments, IReadOnlyList<DepositDto> Deposits);
