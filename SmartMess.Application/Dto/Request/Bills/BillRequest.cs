namespace SmartMess.Application.Dto.Request.Bills;

public record BillRequest(
    BillKind Kind, string Month, DateOnly Date, DateOnly? DueDate, int? CategoryId, string? Payee,
    decimal BaseAmount, decimal AdditionalAmount, ShareRule ShareRule, IReadOnlyList<ShareRequest>? Shares,
    string? Notes, Guid? ReceiptId, bool ConfirmDuplicate = false, string? Reason = null);
