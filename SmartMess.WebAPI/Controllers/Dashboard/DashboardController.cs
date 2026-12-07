using Microsoft.AspNetCore.Mvc;

namespace SmartMess.WebAPI.Controllers.Dashboard;

[ApiController, Route("api/dashboard")]
public class DashboardController(IDashboardService dashboard) : ControllerBase
{
    [HttpGet]
    public Task<OwnerDashboardDto> Get(string? month) => dashboard.GetOwnerAsync(month);

    [HttpGet("me"), MembersAllowed]
    public Task<MemberDashboardDto> Mine(string? month) => dashboard.GetMineAsync(month);
}
