namespace SmartMess.Domain.Models.Bills;

/// <summary>Money the mess paid out against a bill.</summary>
public class BillPayout : FinancialRecord
{
    public int BillId { get; set; }
    public Bill Bill { get; set; } = null!;
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
    public required string PaymentMethod { get; set; }
    public string? Notes { get; set; }
}
