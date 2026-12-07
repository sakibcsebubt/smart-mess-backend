namespace SmartMess.Application.Dto.Response.Deposits;

/// <param name="Credit">Deposits the member has not yet withdrawn or allocated to meals.</param>
public record MemberFundDto(int MemberId, string Name, decimal Deposited, decimal Allocated, decimal Credit);
