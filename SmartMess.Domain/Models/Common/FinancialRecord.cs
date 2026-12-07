namespace SmartMess.Domain.Models.Common;

/// <summary>Financial records are never physically deleted.</summary>
public abstract class FinancialRecord
{
    public int Id { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public int CreatedById { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}
