namespace SmartMess.Application.Services.Interfaces.Deposits;

public interface IDepositService
{
    Task<DepositListDto> ListAsync(LedgerQuery query);
    Task<DepositDto> CreateAsync(DepositRequest request);
    Task<DepositDto> UpdateAsync(int id, DepositRequest request);
    Task DeleteAsync(int id, string? reason);
    /// <summary>Called after saving: no one can withdraw or allocate more than they deposited.</summary>
    Task EnsureCreditAsync(int memberId);
    Task<decimal> CreditAsync(int memberId);
}
