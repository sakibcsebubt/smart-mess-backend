using Microsoft.AspNetCore.Mvc;

namespace SmartMess.WebAPI.Controllers.Settlements;

[ApiController, Route("api/settlements")]
public class SettlementsController(ISettlementService settlements, IPaymentService payments) : ControllerBase
{
    [HttpGet, MembersAllowed]
    public Task<List<MonthDto>> Months() => settlements.ListMonthsAsync();

    [HttpGet("{month}")]
    public Task<SettlementDto> Get(string month) => settlements.GetAsync(month);

    [HttpGet("{month}/members/{memberId:int}"), MembersAllowed]
    public Task<StatementDto> Statement(string month, int memberId) => settlements.GetStatementAsync(month, memberId);

    [HttpPost("{month}/allocate-deposits")]
    public Task<AllocateResult> AllocateDeposits(string month) => payments.AllocateDepositsAsync(month);

    [HttpPost("{month}/close")]
    public Task<SettlementDto> Close(string month) => settlements.CloseAsync(month);

    [HttpPost("{month}/reopen")]
    public Task<SettlementDto> Reopen(string month, ReopenRequest request) => settlements.ReopenAsync(month, request.Reason);
}
