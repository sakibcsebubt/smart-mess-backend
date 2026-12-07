namespace SmartMess.Application.Dto.Request.Deposits;

public record DepositRequest(
    int MemberId, DateOnly Date, decimal Amount, string PaymentMethod, string? Description,
    DepositKind Kind = DepositKind.Deposit, bool ConfirmDuplicate = false, string? Reason = null);
