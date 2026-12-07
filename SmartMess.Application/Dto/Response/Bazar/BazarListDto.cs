namespace SmartMess.Application.Dto.Response.Bazar;

public record BazarListDto(decimal Total, IReadOnlyList<BazarDto> Transactions, IReadOnlyList<NamedAmount> ByCategory, IReadOnlyList<NamedAmount> ByPayer);
