namespace SmartMess.Application.Services.Interfaces.Bills;

public interface IBillService
{
    /// <summary>With a month: that month with shares, plus older unpaid bills. Without: the whole history.</summary>
    Task<BillListDto> ListAsync(BillKind kind, string? month);
    Task<BillDto> CreateAsync(BillRequest request);
    Task<BillDto> UpdateAsync(int id, BillRequest request);
    Task DeleteAsync(int id, string? reason);
    /// <summary>Records money paid to the landlord, Khala or company. The bill's month may already be closed.</summary>
    Task<BillDto> AddPayoutAsync(int billId, PayoutRequest request);
    Task DeletePayoutAsync(int id, string? reason);
}
