namespace SmartMess.Application.Dto.Response.Deposits;

public record FundDto(string Month, FundSummary Fund, IReadOnlyList<MemberFundDto> Members);
