namespace SmartMess.Domain.Models.Bills;

/// <summary>House rent, Khala salary or a utility/household expense.</summary>
public class Bill : FinancialRecord
{
    public BillKind Kind { get; set; }

    /// <summary>Accounting month as yyyyMM.</summary>
    public int Period { get; set; }
    public DateOnly Date { get; set; }
    public DateOnly? DueDate { get; set; }
    public int? CategoryId { get; set; }
    public ExpenseCategory? Category { get; set; }

    /// <summary>Khala, landlord or company name. Empty when not given, so the unique index works.</summary>
    public string Payee { get; set; } = "";
    public decimal BaseAmount { get; set; }

    /// <summary>Additional house charges on top of the rent.</summary>
    public decimal AdditionalAmount { get; set; }
    public decimal Total { get; set; }
    public ShareRule ShareRule { get; set; }
    public string? Notes { get; set; }
    public Guid? ReceiptId { get; set; }
    public StoredFile? Receipt { get; set; }
    public List<BillShare> Shares { get; set; } = [];
    public List<BillPayout> Payouts { get; set; } = [];
}
