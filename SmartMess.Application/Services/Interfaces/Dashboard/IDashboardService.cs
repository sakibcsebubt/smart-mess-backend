namespace SmartMess.Application.Services.Interfaces.Dashboard;

public interface IDashboardService
{
    Task<OwnerDashboardDto> GetOwnerAsync(string? month);
    Task<MemberDashboardDto> GetMineAsync(string? month);
}
