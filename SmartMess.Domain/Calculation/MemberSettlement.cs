namespace SmartMess.Domain.Calculation;

public record MemberSettlement(
    int MemberId, string Name, int Days, decimal Meals,
    decimal MealCost, decimal Rent, decimal Khala, decimal Utility, decimal Other,
    decimal PreviousBalance, decimal TotalPayable, decimal Payments, decimal Balance,
    decimal Deposited, decimal Allocated, decimal DepositCredit, IReadOnlyList<ChargeLine> Charges);
