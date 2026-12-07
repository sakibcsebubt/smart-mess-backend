namespace SmartMess.Domain.Models.Bazar;

public class BazarItem
{
    public int Id { get; set; }
    public int BazarTransactionId { get; set; }
    public BazarTransaction Transaction { get; set; } = null!;
    public int CategoryId { get; set; }
    public ExpenseCategory Category { get; set; } = null!;
    public required string Name { get; set; }
    public decimal Quantity { get; set; }
    public required string Unit { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total { get; set; }
}
