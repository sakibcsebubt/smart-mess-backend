using Microsoft.AspNetCore.Mvc;

namespace SmartMess.WebAPI.Controllers.Bills;

[ApiController, Route("api/bills")]
public class BillsController(IBillService bills) : ControllerBase
{
    [HttpGet]
    public Task<BillListDto> List(BillKind kind, string? month) => bills.ListAsync(kind, month);

    [HttpPost]
    public Task<BillDto> Create(BillRequest request) => bills.CreateAsync(request);

    [HttpPut("{id:int}")]
    public Task<BillDto> Update(int id, BillRequest request) => bills.UpdateAsync(id, request);

    [HttpDelete("{id:int}")]
    public Task Delete(int id, string? reason) => bills.DeleteAsync(id, reason);

    [HttpPost("{id:int}/payouts")]
    public Task<BillDto> Pay(int id, PayoutRequest request) => bills.AddPayoutAsync(id, request);

    [HttpDelete("payouts/{id:int}")]
    public Task DeletePayout(int id, string? reason) => bills.DeletePayoutAsync(id, reason);
}
