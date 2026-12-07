namespace SmartMess.Application.Dto.Response.Meals;

public record DatedMealEntry(DateOnly Date, int MemberId, int MealTypeId, decimal Quantity);
