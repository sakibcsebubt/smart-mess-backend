namespace SmartMess.Domain.Calculation;

public record SettlementTotals(
    decimal MealCost, decimal Rent, decimal Khala, decimal Utility, decimal Other, decimal Expenses,
    decimal PreviousBalance, decimal Payments, decimal Outstanding, decimal Advance);
