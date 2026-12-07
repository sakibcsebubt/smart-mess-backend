namespace SmartMess.Domain.Models.Bills;

/// <summary>Stored for custom sharing only. Other rules are calculated.</summary>
public class BillShare
{
    public int Id { get; set; }
    public int BillId { get; set; }
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public decimal Amount { get; set; }
}
