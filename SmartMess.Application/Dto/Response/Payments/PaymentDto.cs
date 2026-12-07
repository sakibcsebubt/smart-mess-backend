namespace SmartMess.Application.Dto.Response.Payments;

public record PaymentDto(int Id, int MemberId, string Member, DateOnly Date, PaymentType Type, decimal Amount, string PaymentMethod, string? Description);
