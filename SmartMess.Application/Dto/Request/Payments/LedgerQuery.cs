namespace SmartMess.Application.Dto.Request.Payments;

public record LedgerQuery(string? Month, DateOnly? From, DateOnly? To, int? MemberId);
