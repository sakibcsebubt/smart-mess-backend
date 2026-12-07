namespace SmartMess.Application.Dto.Response.Dashboard;

/// <param name="Income">Cash received: deposits and payments, less withdrawals and refunds.</param>
public record TrendDto(string Month, string Label, decimal Income, decimal Expense);
