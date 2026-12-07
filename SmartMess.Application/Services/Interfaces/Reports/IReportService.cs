namespace SmartMess.Application.Services.Interfaces.Reports;

public interface IReportService
{
    IReadOnlyList<ReportInfo> List();
    Task<ReportTable> BuildAsync(string key, ReportQuery query);
    Task<ReportTable> StatementAsync(string? month, int memberId);
}
