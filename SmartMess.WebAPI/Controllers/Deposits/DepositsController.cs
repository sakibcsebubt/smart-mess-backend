using Microsoft.AspNetCore.Mvc;

namespace SmartMess.WebAPI.Controllers.Deposits;

[ApiController, Route("api/deposits")]
public class DepositsController(IDepositService deposits, ISettlementService settlements) : ControllerBase
{
    [HttpGet, MembersAllowed]
    public Task<DepositListDto> List([FromQuery] LedgerQuery query) => deposits.ListAsync(query);

    [HttpGet("fund"), MembersAllowed]
    public Task<FundDto> Fund(string? month) => settlements.GetFundAsync(month);

    [HttpPost]
    public Task<DepositDto> Create(DepositRequest request) => deposits.CreateAsync(request);

    [HttpPut("{id:int}")]
    public Task<DepositDto> Update(int id, DepositRequest request) => deposits.UpdateAsync(id, request);

    [HttpDelete("{id:int}")]
    public Task Delete(int id, string? reason) => deposits.DeleteAsync(id, reason);
}
