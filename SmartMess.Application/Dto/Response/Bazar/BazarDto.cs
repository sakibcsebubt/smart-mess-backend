namespace SmartMess.Application.Dto.Response.Bazar;

public record BazarDto(
    int Id, DateOnly Date, PersonDto? PurchasedBy, PersonDto? PaidBy, string PaymentMethod, string? Notes, Guid? ReceiptId,
    decimal Total, IReadOnlyList<BazarItemDto> Items);
