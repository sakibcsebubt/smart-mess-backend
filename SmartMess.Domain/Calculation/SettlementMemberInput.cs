namespace SmartMess.Domain.Calculation;

/// <param name="Payments">Net effect of payments: refunds are already subtracted.</param>
/// <param name="Allocated">The part of the payments that was allocated from bazar deposits.</param>
/// <param name="DepositCredit">Deposits not yet withdrawn or allocated at the end of the month.</param>
public record SettlementMemberInput(
    int Id, string Name, DateOnly Joining, DateOnly? Leaving,
    decimal Meals, decimal PreviousBalance, decimal Payments, decimal Deposited, decimal Allocated, decimal DepositCredit);
