namespace SmartMess.Persistence.DTOs;

public record BazarItemRow(
    DateOnly Date, string Name, string Category, bool IncludeInMealRate, decimal Quantity, string Unit,
    decimal UnitPrice, decimal Total, string? PurchasedBy, string? PaidBy);
