namespace SmartMess.Application.Dto.Response.Bills;

public record BillShareDto(int MemberId, string Name, decimal Amount, string Basis);
