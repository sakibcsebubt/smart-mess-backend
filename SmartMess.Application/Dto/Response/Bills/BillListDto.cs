namespace SmartMess.Application.Dto.Response.Bills;

/// <param name="Earlier">Bills of earlier months that are not fully paid.</param>
public record BillListDto(decimal Total, decimal Paid, decimal Due, decimal EarlierDue, IReadOnlyList<BillDto> Bills, IReadOnlyList<BillDto> Earlier);
