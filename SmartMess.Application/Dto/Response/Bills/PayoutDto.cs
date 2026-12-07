namespace SmartMess.Application.Dto.Response.Bills;

public record PayoutDto(int Id, DateOnly Date, decimal Amount, string PaymentMethod, string? Notes);
