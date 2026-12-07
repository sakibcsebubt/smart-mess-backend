namespace SmartMess.Domain.Models.Settlements;

public class MonthlySettlement
{
    public int Id { get; set; }
    public int Period { get; set; }
    public DateTimeOffset ClosedAt { get; set; }
    public int ClosedById { get; set; }

    /// <summary>The full calculation as it was when the month was closed.</summary>
    public required string SnapshotJson { get; set; }
    public DateTimeOffset? ReopenedAt { get; set; }
    public string? ReopenReason { get; set; }
}
