namespace SmartMess.Application.Dto.Response.Deposits;

public record DepositListDto(decimal Deposited, decimal Withdrawn, IReadOnlyList<DepositDto> Deposits);
