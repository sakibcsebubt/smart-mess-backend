namespace SmartMess.Domain.Calculation;

public record FundSummary(decimal Opening, decimal Deposited, decimal Withdrawn, decimal Spent)
{
    public decimal Remaining => Opening + Deposited - Withdrawn - Spent;
}
