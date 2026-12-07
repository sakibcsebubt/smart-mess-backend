namespace SmartMess.Application.Services.Interfaces.Settlements;

public interface ISettlementService
{
    Task<SettlementDto> GetAsync(string? month);
    /// <summary>The stored snapshot for a closed month, otherwise a fresh calculation.</summary>
    Task<SettlementResult> CalculateAsync(Period period);
    /// <summary>Results for every month in the range, oldest first.</summary>
    Task<List<SettlementResult>> CalculateManyAsync(Period from, Period to);
    Task<StatementDto> GetStatementAsync(string? month, int memberId);
    Task<FundDto> GetFundAsync(string? month);
    /// <summary>All months from the first record to the current one, newest first.</summary>
    Task<List<MonthDto>> ListMonthsAsync();
    Task<SettlementDto> CloseAsync(string month);
    Task<SettlementDto> ReopenAsync(string month, string? reason);
}
