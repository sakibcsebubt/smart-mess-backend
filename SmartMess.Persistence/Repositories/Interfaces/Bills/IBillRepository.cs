namespace SmartMess.Persistence.Repositories.Interfaces.Bills;

public interface IBillRepository : IGenericRepository<Bill>
{
    Task<Bill?> FindFullAsync(int id);
    Task<List<Bill>> GetByKindAsync(BillKind kind);
    Task<List<Bill>> GetByMonthAsync(BillKind kind, int period);
    Task<List<Bill>> GetUnpaidBeforeAsync(BillKind kind, int period);
    Task<List<Bill>> GetPeriodsAsync(int first, int last);
    Task<bool> RentExistsAsync(int period);
    Task<bool> KhalaExistsAsync(int period, string payee);
    Task<bool> UtilityExistsAsync(int period, int? categoryId, decimal amount);
    Task<BillPayout?> FindPayoutAsync(int id);
    void AddPayout(BillPayout payout);
    Task<int?> GetFirstPeriodAsync();
}
