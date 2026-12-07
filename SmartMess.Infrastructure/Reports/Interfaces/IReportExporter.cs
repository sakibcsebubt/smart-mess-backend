namespace SmartMess.Infrastructure.Reports.Interfaces;

public interface IReportExporter
{
    byte[] ToExcel(ReportTable table);
    byte[] ToPdf(ReportTable table, DateOnly printedOn);
}
