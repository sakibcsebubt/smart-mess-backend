namespace SmartMess.Application.Dto.Response.Dashboard;

public record RecentBazarDto(int Id, DateOnly Date, string Items, string? PurchasedBy, decimal Total);
