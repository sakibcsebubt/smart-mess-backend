namespace SmartMess.Application.Dto.Request.Bazar;

public record BazarItemRequest(string Name, int CategoryId, decimal Quantity, string Unit, decimal UnitPrice);
