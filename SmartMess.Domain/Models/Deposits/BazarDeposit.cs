namespace SmartMess.Domain.Models.Deposits;

public class BazarDeposit : FinancialRecord
{
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public DepositKind Kind { get; set; } = DepositKind.Deposit;
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
    public required string PaymentMethod { get; set; }
    public string? Description { get; set; }
}
