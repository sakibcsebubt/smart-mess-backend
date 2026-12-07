namespace SmartMess.Application.Dto.Request.Payments;

public record PaymentRequest(
    int MemberId, DateOnly Date, PaymentType Type, decimal Amount, string PaymentMethod, string? Description,
    bool ConfirmDuplicate = false, string? Reason = null);
