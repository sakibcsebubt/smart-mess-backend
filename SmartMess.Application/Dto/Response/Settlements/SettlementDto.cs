namespace SmartMess.Application.Dto.Response.Settlements;

public record SettlementDto(
    SettlementResult Result, bool IsClosed, DateTimeOffset? ClosedAt, bool CanClose, string? CloseBlockedBy, bool CanReopen);
