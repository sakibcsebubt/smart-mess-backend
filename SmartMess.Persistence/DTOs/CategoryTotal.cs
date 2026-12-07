namespace SmartMess.Persistence.DTOs;

public record CategoryTotal(string Name, bool IncludeInMealRate, int Count, decimal Total);
