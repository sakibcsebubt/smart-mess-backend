namespace SmartMess.Application.Dto.Response.Dashboard;

public record BalanceDto(int MemberId, string Name, decimal Payable, decimal Paid, decimal Balance);
