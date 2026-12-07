namespace SmartMess.Application.Dto.Request.Meals;

public record SaveMealDayRequest(DateOnly Date, IReadOnlyList<MealEntry> Entries, string? Reason);
