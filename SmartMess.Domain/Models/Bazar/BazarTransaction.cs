namespace SmartMess.Domain.Models.Bazar;

public class BazarTransaction : FinancialRecord
{
    public DateOnly Date { get; set; }
    public int? PurchasedById { get; set; }
    public Member? PurchasedBy { get; set; }

    /// <summary>Member whose deposit was used. Null means the shared fund.</summary>
    public int? PaidById { get; set; }
    public Member? PaidBy { get; set; }
    public required string PaymentMethod { get; set; }
    public string? Notes { get; set; }
    public Guid? ReceiptId { get; set; }
    public StoredFile? Receipt { get; set; }
    public decimal Total { get; set; }
    public List<BazarItem> Items { get; set; } = [];
}
