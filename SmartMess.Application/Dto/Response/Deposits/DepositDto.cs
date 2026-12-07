namespace SmartMess.Application.Dto.Response.Deposits;

public record DepositDto(int Id, int MemberId, string Member, DepositKind Kind, DateOnly Date, decimal Amount, string PaymentMethod, string? Description);
