namespace SmartMess.Application.Dto.Response.Bazar;

public record BazarItemDto(string Name, int CategoryId, string Category, decimal Quantity, string Unit, decimal UnitPrice, decimal Total);
