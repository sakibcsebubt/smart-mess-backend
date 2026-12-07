using Microsoft.AspNetCore.Mvc;

namespace SmartMess.WebAPI.Controllers.Payments;

[ApiController, Route("api/payments")]
public class PaymentsController(IPaymentService payments) : ControllerBase
{
    [HttpGet, MembersAllowed]
    public Task<PaymentListDto> List([FromQuery] LedgerQuery query) => payments.ListAsync(query);

    [HttpPost]
    public Task<PaymentDto> Create(PaymentRequest request) => payments.CreateAsync(request);

    [HttpPut("{id:int}")]
    public Task<PaymentDto> Update(int id, PaymentRequest request) => payments.UpdateAsync(id, request);

    [HttpDelete("{id:int}")]
    public Task Delete(int id, string? reason) => payments.DeleteAsync(id, reason);
}
