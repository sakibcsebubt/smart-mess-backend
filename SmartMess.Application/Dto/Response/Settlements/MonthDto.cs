namespace SmartMess.Application.Dto.Response.Settlements;

public record MonthDto(string Month, string Label, bool IsClosed, DateTimeOffset? ClosedAt);
