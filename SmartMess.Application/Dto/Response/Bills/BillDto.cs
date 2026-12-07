namespace SmartMess.Application.Dto.Response.Bills;

public record BillDto(
    int Id, BillKind Kind, string Month, DateOnly Date, DateOnly? DueDate, int? CategoryId, string Label, string Payee,
    decimal BaseAmount, decimal AdditionalAmount, decimal Total, ShareRule ShareRule, string? Notes, Guid? ReceiptId,
    decimal Paid, decimal Due, BillStatus Status, bool InMealRate,
    IReadOnlyList<BillShareDto> Shares, IReadOnlyList<PayoutDto> Payouts);
