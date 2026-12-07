namespace SmartMess.Application.Dto.Response.Payments;

/// <param name="Total">Net effect on member balances. Refunds count as negative.</param>
public record PaymentListDto(decimal Total, IReadOnlyList<PaymentDto> Payments);
