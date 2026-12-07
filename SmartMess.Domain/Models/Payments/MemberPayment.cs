namespace SmartMess.Domain.Models.Payments;

public class MemberPayment : FinancialRecord
{
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public DateOnly Date { get; set; }
    public PaymentType Type { get; set; }

    /// <summary>Positive, except adjustments, which are negative when they charge the member.</summary>
    public decimal Amount { get; set; }
    public required string PaymentMethod { get; set; }
    public string? Description { get; set; }
}
