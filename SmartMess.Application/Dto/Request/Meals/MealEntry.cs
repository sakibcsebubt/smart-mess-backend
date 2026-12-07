namespace SmartMess.Application.Dto.Request.Meals;

public record MealEntry(int MemberId, int MealTypeId, decimal Quantity);
