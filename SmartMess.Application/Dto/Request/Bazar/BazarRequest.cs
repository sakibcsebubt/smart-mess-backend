namespace SmartMess.Application.Dto.Request.Bazar;

/// <param name="PaidById">Member whose deposit was used. Null means the shared fund.</param>
public record BazarRequest(
    DateOnly Date, int? PurchasedById, int? PaidById, string PaymentMethod, string? Notes, Guid? ReceiptId,
    IReadOnlyList<BazarItemRequest> Items, bool ConfirmDuplicate = false, string? Reason = null);
