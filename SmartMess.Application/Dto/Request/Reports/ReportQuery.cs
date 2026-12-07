namespace SmartMess.Application.Dto.Request.Reports;

public record ReportQuery(string? Month, DateOnly? From, DateOnly? To, int? MemberId);
