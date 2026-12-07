namespace SmartMess.Persistence.Repositories.Interfaces.Deposits;

public interface IBazarDepositRepository : IGenericRepository<BazarDeposit>
{
    Task<BazarDeposit?> FindWithMemberAsync(int id);
    /// <summary>Newest first.</summary>
    Task<List<BazarDeposit>> GetRangeAsync(DateOnly from, DateOnly to, int? memberId = null);
    Task<DateOnly?> GetFirstDateAsync();
    Task<List<BazarDeposit>> GetUntilAsync(DateOnly to);
    Task<bool> ExistsSameAsync(int memberId, DateOnly date, decimal amount, DepositKind kind);
    /// <summary>Deposits less withdrawals.</summary>
    Task<decimal> GetNetAsync(int memberId);
}
