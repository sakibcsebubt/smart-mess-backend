namespace SmartMess.Persistence.Repositories.Implementations.Payments;

public class MemberPaymentRepository(SmartMessDbContext db) : GenericRepository<MemberPayment>(db), IMemberPaymentRepository
{
    public Task<MemberPayment?> FindWithMemberAsync(int id) =>
        Db.MemberPayments.Include(x => x.Member).SingleOrDefaultAsync(x => x.Id == id);

    public Task<List<MemberPayment>> GetRangeAsync(DateOnly from, DateOnly to, int? memberId = null) =>
        Db.MemberPayments.AsNoTracking().Include(x => x.Member)
            .Where(x => x.Date >= from && x.Date <= to && (memberId == null || x.MemberId == memberId))
            .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id).ToListAsync();

    public Task<DateOnly?> GetFirstDateAsync() =>
        Db.MemberPayments.MinAsync(x => (DateOnly?)x.Date);

    public Task<List<MemberPayment>> GetForSettlementAsync(DateOnly from, DateOnly to) =>
        Db.MemberPayments.AsNoTracking().Where(p => p.Date <= to && (p.Date >= from || p.Type == PaymentType.BazarAllocation)).ToListAsync();

    public Task<bool> ExistsSameAsync(int memberId, DateOnly date, decimal amount, PaymentType type) =>
        Db.MemberPayments.AnyAsync(p => p.MemberId == memberId && p.Date == date && p.Amount == amount && p.Type == type);

    public Task<decimal> GetAllocatedAsync(int memberId) =>
        Db.MemberPayments.Where(p => p.MemberId == memberId && p.Type == PaymentType.BazarAllocation).SumAsync(p => p.Amount);
}
