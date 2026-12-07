namespace SmartMess.Application.Dto.Request.Bills;

public record PayoutRequest(DateOnly Date, decimal Amount, string PaymentMethod, string? Notes);
