namespace SmartMess.Application.Services.Interfaces.Payments;

public interface IPaymentService
{
    Task<PaymentListDto> ListAsync(LedgerQuery query);
    Task<PaymentDto> CreateAsync(PaymentRequest request);
    Task<PaymentDto> UpdateAsync(int id, PaymentRequest request);
    Task DeleteAsync(int id, string? reason);
    /// <summary>The owner's one-click settlement: covers each member's meal cost from their unused deposit.</summary>
    Task<AllocateResult> AllocateDepositsAsync(string month);
}
