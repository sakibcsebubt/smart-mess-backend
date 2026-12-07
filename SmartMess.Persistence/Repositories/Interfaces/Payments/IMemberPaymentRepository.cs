namespace SmartMess.Persistence.Repositories.Interfaces.Payments;

public interface IMemberPaymentRepository : IGenericRepository<MemberPayment>
{
    Task<MemberPayment?> FindWithMemberAsync(int id);
    /// <summary>Newest first.</summary>
    Task<List<MemberPayment>> GetRangeAsync(DateOnly from, DateOnly to, int? memberId = null);
    Task<DateOnly?> GetFirstDateAsync();
    /// <summary>Payments of the range and all earlier allocations, which the running deposit credit needs.</summary>
    Task<List<MemberPayment>> GetForSettlementAsync(DateOnly from, DateOnly to);
    Task<bool> ExistsSameAsync(int memberId, DateOnly date, decimal amount, PaymentType type);
    Task<decimal> GetAllocatedAsync(int memberId);
}
